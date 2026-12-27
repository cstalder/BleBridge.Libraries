using System.Diagnostics;
using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.Exceptions;

namespace BleExplorerMaui;

public class BleGattExplorer
{
    private readonly IAdapter _adapter;
    private readonly IBluetoothLE _bluetoothLe;

    public BleGattExplorer()
    {
        _bluetoothLe = CrossBluetoothLE.Current;
        _adapter = CrossBluetoothLE.Current.Adapter;
    }

    public async Task DiscoverGattAsync(IDevice device)
    {
        try
        {
            // Connexion au device
            Debug.WriteLine($"Connecting to {device.Name}...");
            await _adapter.ConnectToDeviceAsync(device);

            // Découverte des services
            var services = await device.GetServicesAsync();
            Debug.WriteLine($"Discovered {services.Count} services.");

            foreach (var service in services)
            {
                Debug.WriteLine($"[Service] UUID: {service.Id} | IsPrimary: {service.IsPrimary}");

                // Découverte des caractéristiques
                var characteristics = await service.GetCharacteristicsAsync();
                foreach (var characteristic in characteristics)
                {
                    Debug.WriteLine($"    [Characteristic] UUID: {characteristic.Id}");
                    Debug.WriteLine($"        Properties: {characteristic.Properties}");

                    // Découverte des descripteurs
                    var descriptors = await characteristic.GetDescriptorsAsync();
                    foreach (var descriptor in descriptors)
                    {
                        Debug.WriteLine($"        [Descriptor] UUID: {descriptor.Id}");
                    }
                }
            }
        }
        catch (DeviceConnectionException ex)
        {
            Debug.WriteLine($"Connection failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}