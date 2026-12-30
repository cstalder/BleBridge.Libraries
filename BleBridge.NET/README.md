# BleBridge.NET

This library defines BLE device discovery, sessions, typed GATT services, and device profiles. The [InfoStaDev](../BleBridge.Net.InfoStaDev/README.md) and [InTheHand](../BleBridge.Net.InTheHand.BluetoothLE/README.md) providers implement the shared `IBLEDeviceDiscovery` interface and return `BLEDeviceCandidate` values. Choose a candidate, create its `IBLEDevice` session, then initialize it and access its services. The core targets `netstandard2.1`.

## Use a session supplied by a provider

```csharp
using System;
using System.Threading.Tasks;
using BleBridge.NET.BleDevice;

static async Task PrintServicesAsync(IBLEDevice device)
{
    if (!await device.InitializeAsync())
        return;

    foreach (var service in device.Services)
        Console.WriteLine(service.GetType().Name);
}
```

The caller owns the session and disposes it after use. [IBLEDevice](src/BleDevice/IBLEDevice.cs) also exposes `IsConnectedAsync()`. Each provider determines how it reports connection state. The [heart rate profile](src/BLEProfile/GattHeartRateProfile.cs) is one example of a device profile.

## Add a provider for another BLE library

Applications can use the same discovery, device, and GATT interfaces with a different BLE library. Create a provider project that references BleBridge.NET and the BLE library you want to use. Implement `IBLEDeviceDiscovery` to return device metadata and an `IBLEDevice` factory for each [BLEDeviceCandidate](src/BleDevice/IBLEDeviceDiscovery.cs). Keep platform-specific discovery and session creation in the provider.

1. Implement `IBLEDevice` around the library's device object. During `InitializeAsync()`, discover its services and populate `Services`. Implement connection-state reporting and release subscriptions and device resources in `Dispose()`.
2. Wrap each discovered service with [IService](src/BLEGattService/IService.cs). Map its service UUID to the existing `CharacteristicUuid` property used by the [service factory](src/BLEGattService/BLEGattServiceFactory.cs). Pass the wrapper to `BLEGattServiceFactory.Factory(service)` to reuse the core service implementations.
3. Wrap characteristics with [IBLEGattCharacteristic](src/IBLEGattCharacteristic.cs). Map UUIDs, capability flags, reads, writes, descriptors, and value-change notifications to the underlying library. Use [IBLEGattDescriptor](src/IBLEGattDescriptor.cs) for descriptors.

For a working example, follow [the InTheHand device adapter](../BleBridge.Net.InTheHand.BluetoothLE/src/BleDevice/BleDeviceInTheHand.cs) from service discovery through initialization. Application code such as `PrintServicesAsync` above can then accept a session from the new provider through the same interface.

## Dependencies

The project references `BleApi.net`, `BleApi.Discover.net`, and `System.Threading.Thread`. `WindowsBleDeviceEnumerator` uses Windows SetupAPI for raw Windows device enumeration. Applications using another BLE stack can implement `IBLEDeviceDiscovery` in their chosen provider.
