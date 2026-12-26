# BleApi.Discover.net

This library uses Windows SetupAPI to enumerate Bluetooth device interfaces. It targets `netstandard2.1`, requires Windows at runtime, and depends on [BleApi.net](../BleApi.net/README.md).

## List BLE interfaces

```csharp
using System;
using BleApi.Discover.net;

var bleInterface = new Guid("781AEE18-7733-4CE4-ADD0-91F41C67B592");
foreach (var device in SetupApiHelper.GetAllBLEDevices(bleInterface))
{
    Console.WriteLine($"{device.PropertyFriendlyName} — {device.DevicePath}");
}
```

The GUID identifies the Windows BLE device interface class. Each [BthLeDeviceInfo](src/DataContracts/BthLeDeviceInfo.cs) includes the interface path and the device properties available from Windows. To open a session for one of these devices, pass its discovery result to the [InfoStaDev provider](../BleBridge.Net.InfoStaDev/README.md).
