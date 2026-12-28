// See https://aka.ms/new-console-template for more information
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;

var selector = BluetoothLEDevice.GetDeviceSelector();
var devices = await DeviceInformation.FindAllAsync(selector);

foreach (var deviceInfo in devices)
{
    Console.WriteLine($"Nom : {deviceInfo.Name}, Id : {deviceInfo.Id}");
}
