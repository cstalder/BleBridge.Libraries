using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using BleApi.Discover.net.DataContracts;
using BleApi.NET;
using static BleApi.Discover.net.SetupAPINet;
using static BleApi.NET.SetupApiConstants;

namespace BleApi.Discover.net
{
    public static class SetupApiHelper
    {
        private const uint Present = 2;
        private const uint DeviceInterfaceFlag = 16;
        private const int NoMoreItems = 259;
        private const int InsufficientBuffer = 122;

        public static IEnumerable<BthLeDeviceInfo> GetAllBLEDevices(Guid interfaceGUID)
        {
            using var set = SetupDiGetClassDevsW(interfaceGUID, IntPtr.Zero, IntPtr.Zero, Present | DeviceInterfaceFlag);
            var devices = new List<BthLeDeviceInfo>();
            if (set.IsInvalid) return devices;
            for (uint index = 0; ; index++)
            {
                var item = new DeviceInterface { Size = (uint)Marshal.SizeOf<DeviceInterface>() };
                if (!SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, interfaceGUID, index, ref item))
                {
                    CheckEnumerationEnd();
                    break;
                }

                var info = new DeviceInfo { Size = (uint)Marshal.SizeOf<DeviceInfo>() };
                SetupDiGetDeviceInterfaceDetailW(set, item, IntPtr.Zero, 0, out uint size, ref info);
                if (size < 6) continue;
                IntPtr buffer = Marshal.AllocHGlobal(checked((int)size));
                string? path;
                try
                {
                    // Unicode detail data has a four-byte header before the path on both architectures.
                    Marshal.WriteInt32(buffer, IntPtr.Size == 8 ? 8 : 6);
                    if (!SetupDiGetDeviceInterfaceDetailW(set, item, buffer, size, out _, ref info)) continue;
                    path = Marshal.PtrToStringUni(IntPtr.Add(buffer, 4));
                }
                finally { Marshal.FreeHGlobal(buffer); }

                string instance = GetInstanceId(set, info);
                if (string.IsNullOrEmpty(path) || instance.Length == 0) continue;
                devices.Add(new BthLeDeviceInfo
                {
                    DevicePath = path,
                    InterfaceFlags = item.Flags,
                    PropertyClassGuid = item.ClassGuid,
                    PropertyClassName = GetClassName(item.ClassGuid),
                    PropertyDeviceInstanceId = instance,
                    PropertyContainerId = ReadGuid(set, info, DEVPKEY_Device_ContainerId),
                    PropertyBTGUID = ReadGuid(set, info, DEVPKEY_Bluetooth_ServiceGUID),
                    PropertyFriendlyName = ReadString(set, info, DEVPKEY_Device_FriendlyName),
                    PropertyBTAddress = ReadString(set, info, DEVPKEY_Bluetooth_DeviceAddress),
                    PropertyBTManufacturer = ReadString(set, info, DEVPKEY_Bluetooth_DeviceManufacturer),
                    PropertyBTProduct = ReadString(set, info, DEVPKEY_Device_PDOName)
                });
            }
            return devices;
        }

        public static IEnumerable<BthDeviceInfo> GetAllBTDevices(Guid interfaceGUID)
        {
            using var set = SetupDiGetClassDevsW(interfaceGUID, IntPtr.Zero, IntPtr.Zero, Present);
            var devices = new List<BthDeviceInfo>();
            if (set.IsInvalid) return devices;
            for (uint index = 0; ; index++)
            {
                var info = new DeviceInfo { Size = (uint)Marshal.SizeOf<DeviceInfo>() };
                if (!SetupDiEnumDeviceInfo(set, index, ref info))
                {
                    CheckEnumerationEnd();
                    break;
                }
                devices.Add(new BthDeviceInfo
                {
                    Name = ReadString(set, info, DEVPKEY_Device_FriendlyName),
                    HardwareId = ReadString(set, info, DEVPKEY_Device_HardwareIds),
                    ClassGUID = info.ClassGuid.ToString("B"),
                    PropertyClassName = GetClassName(info.ClassGuid),
                    DeviceInstanceId = GetInstanceId(set, info)
                });
            }
            return devices;
        }

        private static void CheckEnumerationEnd()
        {
            int error = Marshal.GetLastWin32Error();
            if (error != NoMoreItems) throw new Win32Exception(error);
        }

        private static string GetInstanceId(DeviceInfoSet set, DeviceInfo info)
        {
            SetupDiGetDeviceInstanceIdW(set, info, null, 0, out uint size);
            if (size == 0) return string.Empty;
            var name = new StringBuilder(checked((int)size));
            return SetupDiGetDeviceInstanceIdW(set, info, name, size, out _) ? name.ToString() : string.Empty;
        }

        public static Guid[] GetClassGUIDs(string className)
        {
            if (!SetupDiClassGuidsFromNameW(className, null, 0, out uint count) &&
                Marshal.GetLastWin32Error() != InsufficientBuffer) throw new Win32Exception();
            var result = new Guid[count];
            if (count > 0 && !SetupDiClassGuidsFromNameW(className, result, count, out _)) throw new Win32Exception();
            return result;
        }

        public static string GetClassName(Guid classGuid)
        {
            SetupDiClassNameFromGuidW(classGuid, null, 0, out uint size);
            if (size == 0) return string.Empty;
            var name = new StringBuilder(checked((int)size));
            return SetupDiClassNameFromGuidW(classGuid, name, size, out _) ? name.ToString() : string.Empty;
        }

        private static byte[] ReadProperty(DeviceInfoSet set, DeviceInfo info, DevicePropertyKey key, out DevicePropertyType type)
        {
            SetupDiGetDevicePropertyW(set, info, key, out type, null, 0, out uint size, 0);
            while (size > 0 && Marshal.GetLastWin32Error() == InsufficientBuffer)
            {
                var data = new byte[size];
                if (SetupDiGetDevicePropertyW(set, info, key, out type, data, size, out uint actual, 0))
                {
                    Array.Resize(ref data, checked((int)actual));
                    return data;
                }
                if (actual <= size) break;
                size = actual;
            }
            return Array.Empty<byte>();
        }

        private static Guid ReadGuid(DeviceInfoSet set, DeviceInfo info, DevicePropertyKey key)
        {
            var data = ReadProperty(set, info, key, out var type);
            return type == DevicePropertyType.DEVPROP_TYPE_GUID && data.Length == 16 ? new Guid(data) : Guid.Empty;
        }

        private static string ReadString(DeviceInfoSet set, DeviceInfo info, DevicePropertyKey key)
        {
            var data = ReadProperty(set, info, key, out var type);
            if (type != DevicePropertyType.DEVPROP_TYPE_STRING && (uint)type != 0x2012) return string.Empty;
            var value = Encoding.Unicode.GetString(data);
            int end = value.IndexOf('\0');
            return end >= 0 ? value.Substring(0, end) : value;
        }
    }
}