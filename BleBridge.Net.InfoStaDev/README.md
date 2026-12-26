# BleBridge.Net.InfoStaDev

This provider performs the same role as the [InTheHand provider](../BleBridge.Net.InTheHand.BluetoothLE/README.md). Both expose a BLE device session through `IBLEDevice`. InfoStaDev discovers devices through [BleApi.Discover.net](../BleApi.Discover.net/README.md) and accesses Windows GATT through [BleApi.net](../BleApi.net/README.md). It targets `netstandard2.1` and references [BleBridge.NET](../BleBridge.NET/README.md).

## Open a device known to Windows

```csharp
using System;
using System.Linq;
using BleBridge.Net.InfoStaDev;
using BleBridge.Net.InfoStaDev.BleDevice;

var info = BledDevicesHelper.GetBLEDevices()
    .FirstOrDefault(d => d.PropertyFriendlyName == "My sensor");
if (info is null)
    return;

using var device = new BLEDevice(info);
if (await device.InitializeAsync())
    Console.WriteLine($"{device.Services.Count} services discovered");
```

Replace `My sensor` with the name reported by Windows. Checking the discovery result lets the application handle a missing device before opening a session. [BLEDevice](src/BleDevice/BLEDevice.cs) opens the device to discover its services. Its `IsConnectedAsync()` method reports the initialization state recorded by the provider. The `using` declaration disposes the session and its services at the end of the scope.
