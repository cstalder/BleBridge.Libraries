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

    public BleDeviceInTheHand(BluetoothDevice device)
    {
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
        
        var services = await _device.Gatt.GetPrimaryServicesAsync();

        foreach (GattService service in services)
        {
            Debug.WriteLine($"    Service: {service.Uuid}");
            IService servicePerso = new ServiceInTheHand(service);
            BleBridge.NET.BLEGattService.BLEGattService bLEGattService = BLEGattServiceFactory.Factory(servicePerso);
            Services.Add(bLEGattService);
            await bLEGattService.ConnectAsync();
        }
        
        

        return true;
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
        _device = null;
    }

    private void ClearServices()
    {
        foreach (var service in Services)
            service.Dispose();

        Services.Clear();
    }
}
