using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleApi.NET;
using BleBridge.NET;
using InTheHand.Bluetooth;

namespace BleBridge.Net.InTheHand.BluetoothLE;

public class BleGattCharacteristic : IBLEGattCharacteristic
{
    #region Internal Fields

    internal bool _notificationActive;

    #endregion

    #region Private Fields

    private readonly GattCharacteristic _characteristic;
    private BLEGattValueChangedEventHandler? _notifyEvent;

    #endregion

    #region Public Constructors

    public BleGattCharacteristic(GattCharacteristic characteristic)
    {
        _characteristic = characteristic;
        CharacteristicUuid = BTH_LE_UUID.FromLong(_characteristic.Uuid);
        Descriptors = new List<IBLEGattDescriptor>();
    }

    #endregion

    #region Public Events

    public event BLEGattValueChangedEventHandler Notification
    {
        add => _notifyEvent += value;
        remove => _notifyEvent -= value;
    }

    #endregion

    #region Public Properties

    public BTH_LE_UUID CharacteristicUuid { get; }

    public List<IBLEGattDescriptor> Descriptors { get; }

    public bool IsBroadcastable => (_characteristic.Properties & GattCharacteristicProperties.Broadcast) == GattCharacteristicProperties.Broadcast;

    public bool IsIndicatable => (_characteristic.Properties & GattCharacteristicProperties.Indicate) == GattCharacteristicProperties.Indicate;

    public bool IsNotifiable => (_characteristic.Properties & GattCharacteristicProperties.Notify) == GattCharacteristicProperties.Notify;

    public bool IsReadable => (_characteristic.Properties & GattCharacteristicProperties.Read) == GattCharacteristicProperties.Read;

    public bool IsWritable => (_characteristic.Properties & GattCharacteristicProperties.Write) == GattCharacteristicProperties.Write;

    public bool IsWritableWithoutResponse => (_characteristic.Properties & GattCharacteristicProperties.WriteWithoutResponse) == GattCharacteristicProperties.WriteWithoutResponse;

    #endregion

    #region Public Methods

    public async Task<bool> AddNotificationAsync()
    {
        if (!_notificationActive)
        {
            if (IsNotifiable || IsIndicatable)
            {
                _characteristic.CharacteristicValueChanged += new EventHandler<GattCharacteristicValueChangedEventArgs>(characteristic_CharacteristicValueChanged);
                await _characteristic.StartNotificationsAsync();
                _notificationActive = true;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    public async Task<byte[]> GetValueAsync(bool readFromDevice)
    {
        if (readFromDevice)
        {
            return await _characteristic.ReadValueAsync();
        }

        return _characteristic.Value;
    }

    public async Task LoadDescriptorsAsync()
    {
        Descriptors.Clear();
        var desc = await _characteristic.GetDescriptorsAsync();
        foreach (var descriptor in desc)
        {
            Descriptors.Add(new BleGattDescriptorIn(descriptor));
        }
    }

    public async Task<int> ReliableWriteAsync(byte[] msg)
    {
        await _characteristic.WriteValueWithResponseAsync(msg);
        return 0;
    }

    public void RemoveNotification()
    {
        if (_notificationActive)
        {
            _characteristic.StopNotificationsAsync().Wait();
            _characteristic.CharacteristicValueChanged -= new EventHandler<GattCharacteristicValueChangedEventArgs>(characteristic_CharacteristicValueChanged);
            _notificationActive = false;
        }
    }

    public int Write(byte[] msg)
    {
        _characteristic.WriteValueWithResponseAsync(msg);
        return 0;
    }

    public async Task<int> WriteWithoutResponseAsync(byte[] msg)
    {
        await _characteristic.WriteValueWithoutResponseAsync(msg);
        return 0;
    }

    #endregion

    #region Private Methods

    private void characteristic_CharacteristicValueChanged(object sender, GattCharacteristicValueChangedEventArgs e)
    {
        if (_notifyEvent != null)
        {
            //object[] parameters = new object[] { _characteristic.Service, this, (ushort)0, e.Value };
            //CallDelegate(_notifyEvent, parameters);
            _notifyEvent.Invoke(System.IntPtr.Zero, this, 0, e.Value);
        }
    }

    #endregion

    public void Dispose()
    {
        _characteristic.CharacteristicValueChanged -= characteristic_CharacteristicValueChanged;
        _notificationActive = false;
        _notifyEvent = null;
    }
}
