using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Plugin.BLE.Abstractions.Contracts;

namespace BleBridge.Net.Plugin.BLE;

public static class BledDevicesHelper
{
    public static async Task<IReadOnlyList<IDevice>> ScanAsync(IAdapter adapter, CancellationToken cancellationToken = default)
    {
        await adapter.StartScanningForDevicesAsync(cancellationToken: cancellationToken);
        return new List<IDevice>(adapter.DiscoveredDevices);
    }
}
