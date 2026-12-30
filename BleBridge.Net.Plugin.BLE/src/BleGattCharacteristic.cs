using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BleApi.NET;
using BleBridge.NET;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;

namespace BleBridge.Net.Plugin.BLE;

public sealed class BleGattCharacteristic : IBLEGattCharacteristic
{
    private readonly ICharacteristic _native;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private bool _subscribed;

    public BleGattCharacteristic(ICharacteristic characteristic)
    {
        _native = characteristic ?? throw new ArgumentNullException(nameof(characteristic));
        CharacteristicUuid = BTH_LE_UUID.FromLong(characteristic.Id);
    }

    public BTH_LE_UUID CharacteristicUuid { get; }
    public List<IBLEGattDescriptor> Descriptors { get; } = new();
    public event BLEGattValueChangedEventHandler? Notification;

    private bool Has(CharacteristicPropertyType property) => (_native.Properties & property) != 0;

    public bool IsBroadcastable => Has(CharacteristicPropertyType.Broadcast);
    public bool IsIndicatable => Has(CharacteristicPropertyType.Indicate);
    public bool IsNotifiable => Has(CharacteristicPropertyType.Notify);
    public bool IsReadable => _native.CanRead;
    public bool IsWritable => Has(CharacteristicPropertyType.Write);
    public bool IsWritableWithoutResponse => Has(CharacteristicPropertyType.WriteWithoutResponse);

    public async Task LoadDescriptorsAsync()
    {
        var descriptors = await _native.GetDescriptorsAsync();
        Descriptors.Clear();
        foreach (var descriptor in descriptors)
            Descriptors.Add(new BleGattDescriptor(descriptor));
    }

    public async Task<byte[]> GetValueAsync(bool readFromDevice)
    {
        if (!readFromDevice)
            return _native.Value ?? Array.Empty<byte>();

        var (value, status) = await _native.ReadAsync();
        if (status != 0)
            throw new IOException($"GATT read failed for {_native.Id} (status {status}).");
        return value;
    }

    public async Task<bool> AddNotificationAsync()
    {
        if (_subscribed)
            return true;
        if (!_native.CanUpdate)
            return false;

        _native.ValueUpdated += OnValueUpdated;
        try
        {
            await _native.StartUpdatesAsync();
            _subscribed = true;
            return true;
        }
        catch
        {
            _native.ValueUpdated -= OnValueUpdated;
            throw;
        }
    }

    private void OnValueUpdated(object sender, CharacteristicUpdatedEventArgs args) =>
        Notification?.Invoke(IntPtr.Zero, this, 0, args.Characteristic.Value);

    public Task<int> ReliableWriteAsync(byte[] bytes) =>
        WriteAsync(bytes, CharacteristicWriteType.WithResponse);

    public Task<int> WriteWithoutResponseAsync(byte[] bytes) =>
        WriteAsync(bytes, CharacteristicWriteType.WithoutResponse);

    public int Write(byte[] msg) =>
        WriteAsync(msg, CharacteristicWriteType.Default).GetAwaiter().GetResult();

    private async Task<int> WriteAsync(byte[] bytes, CharacteristicWriteType mode)
    {
        // Plugin.BLE stores the write mode on the characteristic, not on the request.
        await _writeLock.WaitAsync().ConfigureAwait(false);
        var previous = _native.WriteType;
        try
        {
            _native.WriteType = mode;
            return await _native.WriteAsync(bytes).ConfigureAwait(false);
        }
        finally
        {
            _native.WriteType = previous;
            _writeLock.Release();
        }
    }

    public async Task StopNotificationsAsync()
    {
        if (!_subscribed)
            return;

        _native.ValueUpdated -= OnValueUpdated;
        _subscribed = false;
        if (_native.Service.Device.State == DeviceState.Connected)
            await _native.StopUpdatesAsync().ConfigureAwait(false);
    }

    public void Dispose()
    {
        Notification = null;
        StopNotificationsAsync().GetAwaiter().GetResult();
    }
}
