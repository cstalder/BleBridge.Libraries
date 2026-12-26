using BleBridge.Net.InTheHand.BluetoothLE.BleDevice;
using BleBridge.NET.BleDevice;
using InTheHand.Bluetooth;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BleBridge.Net.InTheHand.BluetoothLE
{
    public class BledDevicesHelper
    {
        #region Private Fields

        private static readonly Guid GUID_BLUETOOTHLE_DEVICE_INTERFACE =            new Guid("{781AEE18-7733-4CE4-ADD0-91F41C67B592}");
        //private static readonly Guid GUID_BLUETOOTH_GATT_SERVICE_DEVICE_INTERFACE = new Guid("{6E3BB679-4372-40C8-9EAA-4509DF260CD}");
        #endregion

        #region Public Static Methods

        public static async Task ShowTheAllBleDevicesAsync()
        {
            var devices = await Bluetooth.ScanForDevicesAsync();
            foreach (var device in devices)
            {
                Console.WriteLine($"Nom: {device.Name}, Id: {device.Id}");
                var services = await device.Gatt.GetPrimaryServicesAsync();
                foreach (var service in services)
                {
                    Console.WriteLine($"Service: {service.Uuid}");

                    var characteristics = await service.GetCharacteristicsAsync();

                    if (characteristics.Count == 0)
                    {
                        Console.WriteLine("    Pas de caractéristiques disponibles.");
                        continue;
                    }

                    foreach (var characteristic in characteristics)
                    {
                        var desc = characteristic.Uuid;
                        Console.WriteLine($"    Caractéristique: {characteristic.Uuid} - {desc}");
                    }
                }
            }

        }

        public static async Task<IBLEDevice> GetDeviceInTheHand(string name)
        {
            var devices = await Bluetooth.ScanForDevicesAsync();
            var device1 = devices.FirstOrDefault(d => d.Name == name);
            return new BleDeviceInTheHand(device1);
        }
        #endregion
    }
}
