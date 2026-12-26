using System;
using System.Runtime.InteropServices;
using System.Text;
using BleApi.NET;
using Microsoft.Win32.SafeHandles;

namespace BleApi.Discover.net
{
    internal sealed class DeviceInfoSet : SafeHandleZeroOrMinusOneIsInvalid
    {
        private DeviceInfoSet() : base(true) { }
        protected override bool ReleaseHandle() => SetupAPINet.SetupDiDestroyDeviceInfoList(handle);
    }

    internal static class SetupAPINet
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct DeviceInfo
        {
            internal uint Size;
            internal Guid ClassGuid;
            internal uint Instance;
            internal IntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct DeviceInterface
        {
            internal uint Size;
            internal Guid ClassGuid;
            internal uint Flags;
            internal IntPtr Reserved;
        }

        private const string Library = "setupapi.dll";
        [DllImport(Library, ExactSpelling = true, SetLastError = true)]
        internal static extern DeviceInfoSet SetupDiGetClassDevsW(in Guid classGuid, IntPtr enumerator, IntPtr parent, uint flags);
        [DllImport(Library, ExactSpelling = true)]
        internal static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
        [DllImport(Library, SetLastError = true)]
        internal static extern bool SetupDiEnumDeviceInterfaces(DeviceInfoSet set, IntPtr device, in Guid classGuid, uint index, ref DeviceInterface data);
        [DllImport(Library, ExactSpelling = true, SetLastError = true)]
        internal static extern bool SetupDiGetDeviceInterfaceDetailW(DeviceInfoSet set, in DeviceInterface item, IntPtr buffer, uint size, out uint required, ref DeviceInfo info);
        [DllImport(Library, SetLastError = true)]
        internal static extern bool SetupDiEnumDeviceInfo(DeviceInfoSet set, uint index, ref DeviceInfo info);
        [DllImport(Library, ExactSpelling = true, SetLastError = true)]
        internal static extern bool SetupDiGetDevicePropertyW(DeviceInfoSet set, in DeviceInfo info, in DevicePropertyKey key, out DevicePropertyType type, [Out] byte[]? buffer, uint size, out uint required, uint flags);
        [DllImport(Library, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        internal static extern bool SetupDiGetDeviceInstanceIdW(DeviceInfoSet set, in DeviceInfo info, StringBuilder? buffer, uint size, out uint required);
        [DllImport(Library, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        internal static extern bool SetupDiClassNameFromGuidW(in Guid guid, StringBuilder? buffer, uint size, out uint required);
        [DllImport(Library, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        internal static extern bool SetupDiClassGuidsFromNameW(string name, [Out] Guid[]? buffer, uint count, out uint required);
    }
}