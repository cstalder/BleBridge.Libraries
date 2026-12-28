# Samples

Examples demonstrating how to use the BleBridge libraries belong in this directory.

- [HeartRateConsoleCPP](HeartRateConsoleCPP/HeartRateConsoleCPP.vcxproj) reads heart rate notifications using the native Windows Bluetooth GATT API.
- [HeartMonitor](HeartMonitor/HeartMonitor.csproj) is a Windows WPF application that reads heart rate measurements using InTheHand Bluetooth LE and BleBridge.NET.
- [HeartRateConsoleNetCore](HeartRateConsoleNetCore/HeartRateConsoleNetCore.csproj) is a C# console sample that reads heart rate notifications through the native Windows GATT bindings.
- [HeartRateWpf](HeartRateWpf/HeartRateWpf.csproj) is a .NET 6 WPF sample using the InfoStaDev Windows BLE provider to read heart rate notifications.

### Compare heart rate providers locally

From the repository root, run the same WPF sample with either provider:

```powershell
dotnet run --project Samples/HeartRateWpf -c Debug
dotnet run --project Samples/HeartRateWpf -c KettlerLocal
```

Debug and Release use InfoStaDev. KettlerLocal requires the private BleBridge.Net.Kettler checkout alongside this repository and its BleBridge.NET package dependencies. Turn on the configured sensor before launching the Kettler adapter. Close the first session before switching providers. The private binary is copied to the KettlerLocal output for local testing.
- [ListBLEDevicesWithName](ListBLEDevicesWithName/ListBLEDevicesWithName.vcxproj) is a native C++ console sample that lists nearby BLE devices and their Windows friendly names.
- [BleExplorerMaui](BleExplorerMaui/BleExplorerMaui.csproj) is a .NET MAUI app that scans and inspects BLE GATT services with Plugin.BLE.
- [BleBridgeExplorerMaui](BleBridgeExplorerMaui/BleBridgeExplorerMaui.csproj) explores BLE devices through the BleBridge InfoStaDev provider in a .NET MAUI app.

- [ListDeviceConsole](ListDeviceConsole/ListDeviceConsole.csproj) lists BLE devices using the Windows Bluetooth API and lists Windows BLE device names through the Windows Bluetooth API.
- [Plugin.BleExplorer](Plugin.BleExplorer/Plugin.BleExplorer.csproj) is a WPF sample that scans nearby devices and displays their GATT services and characteristics using InTheHand.BluetoothLE and BleBridge.NET.

