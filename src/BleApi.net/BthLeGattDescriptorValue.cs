using System;
using System.Runtime.InteropServices;

namespace BleApi.NET
{
    //https://docs.microsoft.com/en-us/windows/win32/api/bthledef/ns-bthledef-bth_le_gatt_descriptor_value
    [StructLayout(LayoutKind.Sequential)]
    public struct BTH_LE_GATT_DESCRIPTOR_VALUE
    {
        [MarshalAs(UnmanagedType.U4)]
        public BTH_LE_GATT_DESCRIPTOR_TYPE DescriptorType;

        public BTH_LE_UUID DescriptorUuid;

        [MarshalAs(UnmanagedType.U1)]
        public byte Format;

        [MarshalAs(UnmanagedType.U1)]
        public byte Exponent;

        public BTH_LE_UUID Unit_;

        [MarshalAs(UnmanagedType.U1)]
        public byte NameSpace;

        public BTH_LE_UUID Description;

        [MarshalAs(UnmanagedType.U4)]
        public uint DataSize;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1, ArraySubType = UnmanagedType.U1)]
        public byte[] Data;

        public BTH_LE_GATT_DESCRIPTOR_VALUE(IntPtr p)
        {
            Type t = typeof(BTH_LE_GATT_DESCRIPTOR_VALUE);
            int ofs = Marshal.OffsetOf(t, "DescriptorType").ToInt32();
            DescriptorType = (BTH_LE_GATT_DESCRIPTOR_TYPE)Marshal.ReadInt32(p, ofs);
            ofs = Marshal.OffsetOf(t, "DescriptorUuid").ToInt32();
            IntPtr ptr = Helper.IncPtr(p, ofs);
            DescriptorUuid = (BTH_LE_UUID)Marshal.PtrToStructure(ptr, typeof(BTH_LE_UUID));
            ofs = Marshal.OffsetOf(t, "Format").ToInt32();
            ptr = Helper.IncPtr(p, ofs);
            Format = Marshal.ReadByte(ptr);
            ofs = Marshal.OffsetOf(t, "Exponent").ToInt32();
            ptr = Helper.IncPtr(p, ofs);
            Exponent = Marshal.ReadByte(ptr);
            ofs = Marshal.OffsetOf(t, "Unit_").ToInt32();
            ptr = Helper.IncPtr(p, ofs);
            Unit_ = (BTH_LE_UUID)Marshal.PtrToStructure(ptr, typeof(BTH_LE_UUID));
            ofs = Marshal.OffsetOf(t, "NameSpace").ToInt32();
            ptr = Helper.IncPtr(p, ofs);
            NameSpace = Marshal.ReadByte(ptr);
            ofs = Marshal.OffsetOf(t, "Description").ToInt32();
            ptr = Helper.IncPtr(p, ofs);
            Description = (BTH_LE_UUID)Marshal.PtrToStructure(ptr, typeof(BTH_LE_UUID));
            ofs = Marshal.OffsetOf(t, "DataSize").ToInt32();
            DataSize = (uint)Marshal.ReadInt32(p, ofs);
            Data = new byte[DataSize];
            if (DataSize > 0)
            {
                ofs = Marshal.OffsetOf(t, "Data").ToInt32();
                for (int i = 0; i < DataSize; i++)
                {
                    Data[i] = Marshal.ReadByte(p, ofs + i);
                }
            }
        }
    }
}
