using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BleBridge.NET.BleDevice;

/// <summary>Finds BLE devices and creates sessions for the selected device.</summary>
public interface IBLEDeviceDiscovery
{
    Task<IReadOnlyList<BLEDeviceCandidate>> DiscoverAsync(CancellationToken cancellationToken = default);
}

/// <summary>A discoverable BLE device and a factory for its session.</summary>
public sealed class BLEDeviceCandidate
{
    public BLEDeviceCandidate(string name, string id, string? bluetoothAddress, Func<IBLEDevice> createDevice)
    {
        Name = name;
        Id = id;
        BluetoothAddress = bluetoothAddress;
        CreateDevice = createDevice;
    }

    public string Name { get; }
    public string Id { get; }
    public string? BluetoothAddress { get; }
    public Func<IBLEDevice> CreateDevice { get; }
}
