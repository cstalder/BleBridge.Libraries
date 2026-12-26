using System.Runtime.InteropServices;

namespace BleApi.NET
{
    // https://docs.microsoft.com/zh-cn/windows/win32/api/bthledef/ns-bthledef-bth_le_gatt_service
    [StructLayout(LayoutKind.Sequential)]
    public struct BTH_LE_GATT_SERVICE
    {
        public BTH_LE_UUID ServiceUuid;
        public ushort AttributeHandle;
    }
}
