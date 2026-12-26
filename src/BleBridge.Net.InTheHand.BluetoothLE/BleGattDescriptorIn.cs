using BleBridge.NET;
using InTheHand.Bluetooth;

namespace BleBridge.Net.InTheHand.BluetoothLE;

public class BleGattDescriptorIn : IBLEGattDescriptor
{
    private readonly GattDescriptor _descriptor;

    public BleGattDescriptorIn(GattDescriptor descriptor)
    {
        _descriptor = descriptor;
    }
}
