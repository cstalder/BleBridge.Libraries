using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BleApi.Discover.net.DataContracts;
using BleBridge.NET;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InfoStaDev.BleDevice;

namespace BleBridge.Net.InfoStaDev;

/// <summary>Discovers BLE devices registered with Windows through InfoStaDev.</summary>
public sealed class BLEDeviceDiscovery : IBLEDeviceDiscovery
{
    private static readonly Guid BluetoothLeDeviceInterface =
        new("{781AEE18-7733-4CE4-ADD0-91F41C67B592}");

    public async Task<IReadOnlyList<BLEDeviceCandidate>> DiscoverAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        List<BthLeDeviceInfo> devices = await Task.Run(
            () => WindowsBleDeviceEnumerator.EnumerateByInterfaceId(BluetoothLeDeviceInterface),
            cancellationToken);

        var candidates = new List<BLEDeviceCandidate>();
        foreach (BthLeDeviceInfo device in devices)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(device.PropertyFriendlyName))
                continue;

            candidates.Add(new BLEDeviceCandidate(
                device.PropertyFriendlyName,
                device.DevicePath,
                device.PropertyBTAddress,
                () => new BLEDevice(device)));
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
