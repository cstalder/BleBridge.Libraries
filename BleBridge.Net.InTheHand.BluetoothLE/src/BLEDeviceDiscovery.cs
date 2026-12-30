using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InTheHand.BluetoothLE.BleDevice;
using InTheHand.Bluetooth;

namespace BleBridge.Net.InTheHand.BluetoothLE;

/// <summary>Lists paired BLE devices through InTheHand Bluetooth.</summary>
public sealed class BLEDeviceDiscovery : IBLEDeviceDiscovery
{
    /// <summary>Optional platform refresh when a service returns no characteristics.</summary>
    public Func<GattService, Task>? RefreshEmptyServiceAsync { get; set; }

    public async Task<IReadOnlyList<BLEDeviceCandidate>> DiscoverAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<BluetoothDevice> devices = (await Bluetooth.GetPairedDevicesAsync()).ToList();

        var candidates = new List<BLEDeviceCandidate>();
        foreach (BluetoothDevice device in devices)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(device.Name))
                continue;

            candidates.Add(new BLEDeviceCandidate(
                device.Name,
                device.Id,
                null,
                () => new BleDeviceInTheHand(device, RefreshEmptyServiceAsync)));
        }

        var uniqueCandidates = new List<BLEDeviceCandidate>();
        var deviceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (BLEDeviceCandidate candidate in candidates)
        {
            if (deviceIds.Add(candidate.Id))
                uniqueCandidates.Add(candidate);
        }

        uniqueCandidates.Sort((first, second) =>
            StringComparer.OrdinalIgnoreCase.Compare(first.Name, second.Name));
        return uniqueCandidates;
    }
}
