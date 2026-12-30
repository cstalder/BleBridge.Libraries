// See https://aka.ms/new-console-template for more information
using BleBridge.NET;
using InTheHand.Bluetooth;
using System.Reflection.PortableExecutable;

var devices = await Bluetooth.ScanForDevicesAsync();
foreach (var device in devices)
{
    Console.WriteLine($"Nom: {device.Name}, Id: {device.Id}");
    var services = await device.Gatt.GetPrimaryServicesAsync();
    foreach (var service in services)
    {
        Console.WriteLine($"    Service: {service.Uuid}");

        var characteristics = await service.GetCharacteristicsAsync();

        if (characteristics.Count == 0)
        {
            Console.WriteLine("        Pas de caractéristiques disponibles.");
            continue;
        }

        foreach (var characteristic in characteristics)
        {
            var desc = characteristic.Uuid;
            Console.WriteLine($"        Caractéristique: {characteristic.Uuid} - {desc}");
        }
    }
}

Console.WriteLine($"******************************************************************************************");

foreach (var device in WindowsBleDeviceEnumerator.EnumerateBluetoothLeDevices())
{
    Console.WriteLine($"BleBridge.NET: {device.PropertyFriendlyName} ({device.DevicePath})");
}


