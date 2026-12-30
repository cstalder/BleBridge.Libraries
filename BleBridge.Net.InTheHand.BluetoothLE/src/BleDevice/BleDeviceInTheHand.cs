using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BleBridge.NET.BleDevice;
using BleBridge.NET.BLEGattService;
using InTheHand.Bluetooth;
using ServiceInTheHand = BleBridge.Net.InTheHand.BluetoothLE.BLEGattService.ServiceInTheHand;

namespace BleBridge.Net.InTheHand.BluetoothLE.BleDevice;

public class BleDeviceInTheHand : IBLEDevice
{
    private BluetoothDevice? _device;
    private List<BleBridge.NET.BLEGattService.BLEGattService> _services;

    private readonly Func<GattService, Task>? _refreshEmptyServiceAsync;

    public BleDeviceInTheHand(BluetoothDevice device) : this(device, null) { }

    internal BleDeviceInTheHand(BluetoothDevice device, Func<GattService, Task>? refreshEmptyServiceAsync)
    {
        _refreshEmptyServiceAsync = refreshEmptyServiceAsync;
        _device = device ?? throw new ArgumentNullException(nameof(device));
        Debug.WriteLine($"Nom: {_device.Name}, Id: {_device.Id}");
        _services = new List<BleBridge.NET.BLEGattService.BLEGattService>();

        _device.GattServerDisconnected += Disconnect;
    }

    private void Disconnect(object sender, EventArgs e)
    {
        ClearServices();
    }

    public async Task<bool> InitializeAsync()
    {
        if (_device == null)
            return false;

        ClearServices();
        
        Debug.WriteLine($"Nom: {_device.Name}, Id: {_device.Id}");
        
        var gatt = _device.Gatt;
        await gatt.ConnectAsync();
        var services = await gatt.GetPrimaryServicesAsync();
        Console.WriteLine($"InTheHand | GATT connected={gatt.IsConnected}, primary services={services.Count}.");

        foreach (GattService service in services)
        {
            Debug.WriteLine($"    Service: {service.Uuid}");
            // The caller loads characteristics on demand through ConnectAsync().
            Services.Add(BLEGattServiceFactory.Factory(new ServiceInTheHand(service, _refreshEmptyServiceAsync)));
        }
        
        

        return Services.Count > 0;
    }

    public List<BleBridge.NET.BLEGattService.BLEGattService> Services => _services;

    public async Task<bool> IsConnectedAsync()
    {
        return _device?.Gatt.IsConnected == true;
    }

    public void Dispose()
    {
        if (_device != null)
            _device.GattServerDisconnected -= Disconnect;

        ClearServices();
        _device?.Gatt.Disconnect();
        _device = null;
    }

    private void ClearServices()
    {
        foreach (var service in Services)
            service.Dispose();

        Services.Clear();
    }
}
