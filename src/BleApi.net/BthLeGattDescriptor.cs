using System.Runtime.InteropServices;

namespace BleApi.NET
{
    //https://docs.microsoft.com/zh-cn/windows/win32/api/bthledef/ns-bthledef-bth_le_gatt_descriptor
    [StructLayout(LayoutKind.Sequential)]
    public struct BTH_LE_GATT_DESCRIPTOR
    {
        [MarshalAs(UnmanagedType.U2)]
        public ushort ServiceHandle;

        [MarshalAs(UnmanagedType.U2)]
        public ushort CharacteristicHandle;

        [MarshalAs(UnmanagedType.U4)]
        public BTH_LE_GATT_DESCRIPTOR_TYPE DescriptorType;

        public BTH_LE_UUID DescriptorUuid;

        [MarshalAs(UnmanagedType.U2)]
        public ushort AttributeHandle;
    }
}
