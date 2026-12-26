# BleApi.net

This library exposes the Windows Bluetooth GATT API to C# callers that manage native device handles and buffers. It targets `netstandard2.1`. Calling the native functions requires Windows.

## Read the services on a device

With an open device handle, call `BluetoothAPIs.BluetoothGATTGetServices` in the `BleApi.NET` namespace. First pass a zero buffer count and a null buffer pointer to obtain the required service count. Check the native result, allocate a buffer for that many service structures, and call the function again. The caller owns the memory it allocates.

See the [native declarations](src/BluetoothAPIs.cs) and [service structure](src/BthLeGattService.cs). To find a device path first, use [BleApi.Discover.net](../BleApi.Discover.net/README.md).

## Dependencies

The project has no explicit NuGet dependencies. For a managed device session, see the [InfoStaDev provider](../BleBridge.Net.InfoStaDev/README.md).
