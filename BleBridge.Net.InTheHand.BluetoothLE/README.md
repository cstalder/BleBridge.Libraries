# BleBridge.Net.InTheHand.BluetoothLE

This provider performs the same role as the [InfoStaDev provider](../BleBridge.Net.InfoStaDev/README.md). Both expose a BLE device session through `IBLEDevice`. This implementation uses `InTheHand.BluetoothLE` for device discovery and GATT access. It targets `netstandard2.1`. Scanning and GATT support depend on the application platform and the InTheHand backend.

## List paired devices

```csharp
using System;
using System.Linq;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InTheHand.BluetoothLE;

IBLEDeviceDiscovery discovery = new BLEDeviceDiscovery();
var devices = await discovery.DiscoverAsync();
var match = devices.FirstOrDefault(device => device.Name == "My sensor");
if (match is null)
    return;

using var device = match.CreateDevice();
if (await device.InitializeAsync())
    Console.WriteLine($"{device.Services.Count} services discovered");
```

Replace `My sensor` with the paired device name. `IBLEDeviceDiscovery` and `BLEDeviceCandidate` are defined by BleBridge.NET and shared with other discovery providers. This provider lists paired devices without a proximity scan. [BleDeviceInTheHand](src/BleDevice/BleDeviceInTheHand.cs) discovers primary GATT services during initialization and clears its local service list when the backend reports a disconnection.

Call `await service.ConnectAsync()` on each selected service before accessing its characteristics. Initialization only lists primary services.

## Dependencies

The project references `BleBridge.NET`, `InTheHand.BluetoothLE` 4.0.41, and `System.Threading.Thread` 4.3.0.
