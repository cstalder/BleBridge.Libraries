# BleBridge.Net.InfoStaDev

This provider performs the same role as the [InTheHand provider](../BleBridge.Net.InTheHand.BluetoothLE/README.md). Both expose a BLE device session through `IBLEDevice`. InfoStaDev discovers devices through [BleApi.Discover.net](../BleApi.Discover.net/README.md) and accesses Windows GATT through [BleApi.net](../BleApi.net/README.md). It targets `netstandard2.1` and references [BleBridge.NET](../BleBridge.NET/README.md).

## Discover devices known to Windows

```csharp
using System;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InfoStaDev;

IBLEDeviceDiscovery discovery = new BLEDeviceDiscovery();
var devices = await discovery.DiscoverAsync();
var deviceInfo = devices.FirstOrDefault(device => device.Name == "My sensor");
if (deviceInfo is null)
    return;

using var device = deviceInfo.CreateDevice();
if (await device.InitializeAsync())
    Console.WriteLine($"{device.Services.Count} services discovered");
```

Replace `My sensor` with the name reported by Windows. `IBLEDeviceDiscovery` and `BLEDeviceCandidate` are defined by BleBridge.NET and shared with other discovery providers. Discovery returns metadata; `CreateDevice()` creates the BLE session only for the selected candidate. [BLEDevice](src/BleDevice/BLEDevice.cs) opens the device to discover its services. Its `IsConnectedAsync()` method reports the initialization state recorded by the provider.
