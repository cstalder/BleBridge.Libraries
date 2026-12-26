using System;
using System.Runtime.InteropServices;
using static BleApi.NET.Helper;

namespace BleApi.NET
{
    //https://docs.microsoft.com/en-us/windows/win32/api/bthledef/ns-bthledef-bth_le_gatt_characteristic_value
    [StructLayout(LayoutKind.Sequential)]
    public struct BTH_LE_GATT_CHARACTERISTIC_VALUE
    {
        [MarshalAs(UnmanagedType.U4)]
        public uint DataSize;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1, ArraySubType = UnmanagedType.U1)]
        public byte[] Data;

        public BTH_LE_GATT_CHARACTERISTIC_VALUE(IntPtr p)
        {
            DataSize = (uint)Marshal.ReadInt32(p);
            int off = Marshal.OffsetOf(typeof(BTH_LE_GATT_CHARACTERISTIC_VALUE), "Data").ToInt32();
            p = IncPtr(p, off);
            if (DataSize == 0)
            {
                Data = null;
            }
            else
            {
                Data = new byte[DataSize];
                for (uint i = 0; i < DataSize; i++)
                {
                    Data[i] = Marshal.ReadByte(p, (int)i);
                }
            }
        }
    }
}
