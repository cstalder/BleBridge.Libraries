using System;

namespace BleBridge.NET
{
    public delegate void BLEGattValueChangedEventHandler(IntPtr hDevice, IBLEGattCharacteristic characteristic, ushort attributeHandle, byte[] value);
}
