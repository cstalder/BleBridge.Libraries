using System;
using System.Runtime.InteropServices;
using System.Text;

namespace BleApi.NET
{
    public class DeviceProperty : IDeviceProperty
    {
        #region Public Constructors

        public DeviceProperty(DevicePropertyKey propertyKey, DevicePropertyType propertyType, IntPtr buffer, uint outsize)
        {
            Key = propertyKey;
            Type = propertyType;

            if (DevicePropertyType.DEVPROP_TYPE_BOOLEAN == propertyType)
            {
                ValueBool = ParseBoolean(buffer, outsize);
            }
            else if (DevicePropertyType.DEVPROP_TYPE_GUID == propertyType)
            {
                ValueGuid = (Guid)Marshal.PtrToStructure(buffer, typeof(Guid));
            }
            else if (DevicePropertyType.DEVPROP_TYPE_STRING == propertyType)
            {
                ValueString = Marshal.PtrToStringAuto(buffer);
            }
            else if (DevicePropertyType.DEVPROP_TYPE_BYTE == propertyType)
            {
                ValueByte = (byte)Marshal.PtrToStructure(buffer, typeof(byte));
            }
            else
            {
                ///throw new ArgumentException();
            }
        }

        #endregion

        #region Public Properties

        public DevicePropertyKey? Key { get; set; }

        public DevicePropertyType Type { get; set; }

        public bool ValueBool { get; set; }

        public byte ValueByte { get; set; }

        public Guid ValueGuid { get; set; }

        public string ValueString { get; set; }

        #endregion

        #region Public Static Methods

        public static string BufferToString(uint outsize, IntPtr buffer)
        {
            byte[] lbuffer = new byte[outsize];
            Marshal.Copy(buffer, lbuffer, 0, (int)outsize);
            int errcode = Marshal.GetLastWin32Error();
            uint ERROR_INVALID_DATA = 13;
            if (errcode == ERROR_INVALID_DATA) return null;
            return Encoding.Unicode.GetString(lbuffer);
        }

        public static bool ParseBoolean(IntPtr p, uint bufferLength)
        {
            if (bufferLength == 1)
            {
                int value = (int)Marshal.ReadByte(p);
                return (value != 0 ? true : false);
            }

            return false;
        }

        public static string ReadString(IntPtr source, int length, int offset = 0)
        {
            char[] stringChars = new char[length];
            for (int i = 0; i < length; i++)
            {
                stringChars[i] = (char)Marshal.ReadInt16(source, i * 2 + offset);
                if (stringChars[i] == 0)
                {
                    length = i;
                    break;
                }
            }

            return new string(stringChars, 0, length);
        }

        #endregion
    }
}
