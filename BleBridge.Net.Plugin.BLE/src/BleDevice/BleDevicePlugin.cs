using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleBridge.NET.BleDevice;
using BleBridge.NET.BLEGattService;
using BleBridge.Net.Plugin.BLE.BLEGattService;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using GattService = BleBridge.NET.BLEGattService.BLEGattService;
using PluginService = global::Plugin.BLE.Abstractions.Contracts.IService;

namespace BleBridge.Net.Plugin.BLE.BleDevice;

public sealed class BleDevicePlugin : IBLEDevice, IAsyncDisposable
{
    private readonly IAdapter _adapter;
    private readonly IDevice _device;
    private bool _ownsConnection;
    private bool _disposed;
    private readonly List<ServicePlugin> _providers = new();
    internal Func<PluginService, Task<PluginService>>? OpenServiceAsync { get; set; }

    public BleDevicePlugin(IAdapter adapter, IDevice device)
    {
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        _device = device ?? throw new ArgumentNullException(nameof(device));
    }

    public List<GattService> Services { get; } = new();

    public Task<bool> IsConnectedAsync() =>
        Task.FromResult(!_disposed && _device.State == DeviceState.Connected);

    public async Task<bool> InitializeAsync()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(BleDevicePlugin));

        if (_device.State != DeviceState.Connected)
        {
            await ClearServicesAsync();
            await _adapter.ConnectToDeviceAsync(_device);
            _ownsConnection = true;
        }
        else if (Services.Count > 0)
        {
            return true;
        }

        try
        {
            foreach (var nativeService in await _device.GetServicesAsync())
            {
                var provider = new ServicePlugin(nativeService) { OpenServiceAsync = OpenServiceAsync };
                _providers.Add(provider);
                var service = BLEGattServiceFactory.Factory(provider);
                Services.Add(service);
            }
            return Services.Count > 0;
        }
        catch
        {
            await ReleaseAsync();
            throw;
        }
    }

    private async Task ClearServicesAsync()
    {
        try
        {
            foreach (var service in Services)
            {
                foreach (BleGattCharacteristic characteristic in service.Characteristics)
                    await characteristic.StopNotificationsAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            foreach (var service in Services)
                service.Dispose();
            Services.Clear();
            foreach (var provider in _providers)
                provider.Dispose();
            _providers.Clear();
        }
    }

    private async Task ReleaseAsync()
    {
        try
        {
            await ClearServicesAsync().ConfigureAwait(false);
        }
        finally
        {
            if (_ownsConnection && _device.State == DeviceState.Connected)
                await _adapter.DisconnectDeviceAsync(_device).ConfigureAwait(false);
            _ownsConnection = false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        await ReleaseAsync().ConfigureAwait(false);
    }

    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();
}
