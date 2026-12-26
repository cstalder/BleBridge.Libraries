using System;
using System.Runtime.InteropServices;

namespace BleApi.NET
{
    [StructLayout(LayoutKind.Sequential)]
    public struct DevicePropertyKey
    {
        public Guid fmtid;
        public uint pid;
    }

    public enum DevicePropertyType : uint
    {
        DEVPROP_TYPE_BYTE = 3,
        DEVPROP_TYPE_GUID = 13,
        DEVPROP_TYPE_BOOLEAN = 17,
        DEVPROP_TYPE_STRING = 18
    }
}