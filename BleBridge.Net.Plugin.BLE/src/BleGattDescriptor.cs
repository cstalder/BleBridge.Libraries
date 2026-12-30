using BleBridge.NET;
using Plugin.BLE.Abstractions.Contracts;

namespace BleBridge.Net.Plugin.BLE;

public sealed class BleGattDescriptor : IBLEGattDescriptor
{
    public BleGattDescriptor(IDescriptor descriptor) => Descriptor = descriptor;

    public IDescriptor Descriptor { get; }
}
