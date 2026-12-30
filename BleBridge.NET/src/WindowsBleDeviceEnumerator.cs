using System;
using System.Collections.Generic;
using System.Linq;
using BleApi.Discover.net;
using BleApi.Discover.net.DataContracts;

namespace BleBridge.NET;

/// <summary>Enumerates BLE device interfaces registered with Windows.</summary>
public static class WindowsBleDeviceEnumerator
{
    private static readonly Guid BluetoothLeDeviceInterface =
        new("{781AEE18-7733-4CE4-ADD0-91F41C67B592}");

    public static List<BthLeDeviceInfo> EnumerateByInterfaceId(Guid interfaceId)
    {
        return SetupApiHelper.GetAllBLEDevices(interfaceId).ToList();
    }

    public static List<BthLeDeviceInfo> EnumerateBluetoothLeDevices()
    {
        return EnumerateByInterfaceId(BluetoothLeDeviceInterface);
    }
}
