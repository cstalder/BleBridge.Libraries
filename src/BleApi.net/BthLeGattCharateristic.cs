using System.Runtime.InteropServices;

namespace BleApi.NET
{
    //https://docs.microsoft.com/en-us/windows/win32/api/bthledef/ns-bthledef-bth_le_gatt_characteristic
    [StructLayout(LayoutKind.Sequential)]
    public struct BTH_LE_GATT_CHARACTERISTIC
    {
        [MarshalAs(UnmanagedType.U2)]
        public ushort ServiceHandle;

        public BTH_LE_UUID CharacteristicUuid;

        [MarshalAs(UnmanagedType.U2)]
        public ushort AttributeHandle;

        [MarshalAs(UnmanagedType.U2)]
        public ushort CharacteristicValueHandle;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsBroadcastable;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsReadable;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsWritable;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsWritableWithoutResponse;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsSignedWritable;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsNotifiable;

        [MarshalAs(UnmanagedType.U1)]
        public bool IsIndicatable;

        [MarshalAs(UnmanagedType.U1)]
        public bool HasExtendedProperties;
    }
}
