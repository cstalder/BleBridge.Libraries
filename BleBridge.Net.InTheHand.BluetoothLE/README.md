# BleBridge.Net.InTheHand.BluetoothLE

This provider performs the same role as the [InfoStaDev provider](../BleBridge.Net.InfoStaDev/README.md). Both expose a BLE device session through `IBLEDevice`. This implementation uses `InTheHand.BluetoothLE` for device discovery and GATT access. It targets `netstandard2.1`. Scanning and GATT support depend on the application platform and the InTheHand backend.

## Select a device and discover its services

```csharp
using System;
using System.Linq;
using BleBridge.Net.InTheHand.BluetoothLE.BleDevice;
using InTheHand.Bluetooth;

var devices = await Bluetooth.ScanForDevicesAsync();
var match = devices.FirstOrDefault(d => d.Name == "My sensor");
if (match is null)
    return;

using var device = new BleDeviceInTheHand(match);
if (await device.InitializeAsync())
    Console.WriteLine($"{device.Services.Count} services discovered");
```

Replace `My sensor` with the advertised device name. [BleDeviceInTheHand](src/BleDevice/BleDeviceInTheHand.cs) discovers primary GATT services during initialization and clears its local service list when the backend reports a disconnection. To print discovered devices and UUIDs to the console, call `BledDevicesHelper.ShowTheAllBleDevicesAsync()`.

## Dependencies

The project references `BleBridge.NET`, `InTheHand.BluetoothLE` 4.0.41, and `System.Threading.Thread` 4.3.0.
