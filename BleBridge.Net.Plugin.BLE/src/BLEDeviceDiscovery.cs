using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BleBridge.NET.BleDevice;
using BleBridge.Net.Plugin.BLE.BleDevice;
using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;

namespace BleBridge.Net.Plugin.BLE;

/// <summary>Lists system devices without starting a proximity scan.</summary>
public sealed class BLEDeviceDiscovery : IBLEDeviceDiscovery
{
    /// <summary>Optionally opens a platform service before characteristic discovery.</summary>
    public Func<IService, Task<IService>>? OpenServiceAsync { get; set; }

    public Task<IReadOnlyList<BLEDeviceCandidate>> DiscoverAsync(CancellationToken cancellationToken = default)
    {
        // Plugin.BLE blocks while Windows enumerates paired devices.
        return Task.Run(() => ListDevices(cancellationToken), cancellationToken);
    }

    private IReadOnlyList<BLEDeviceCandidate> ListDevices(CancellationToken token)
    {
        var adapter = CrossBluetoothLE.Current.Adapter;
        var devices = adapter.GetSystemConnectedOrPairedDevices();
        token.ThrowIfCancellationRequested();

        var candidates = new List<BLEDeviceCandidate>();
        var ids = new HashSet<Guid>();
        foreach (var device in devices)
        {
            if (string.IsNullOrWhiteSpace(device.Name) || !ids.Add(device.Id))
                continue;

            candidates.Add(new BLEDeviceCandidate(device.Name, device.Id.ToString(), null,
                () => new BleDevicePlugin(adapter, device) { OpenServiceAsync = OpenServiceAsync }));
        }

        candidates.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name));
        return candidates;
    }
}
