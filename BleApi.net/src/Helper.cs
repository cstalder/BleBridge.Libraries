using System;
using System.Buffers.Binary;
using System.Text;

namespace BleApi.NET
{
    public class Helper
    {
        #region Internal Static Methods

        public static string ConvertBytes(byte[] buf)
        {
            int length = buf.Length;
            for (int i = buf.Length - 1; i >= 0; i--)
            {
                if ((buf[i] != 0) && (buf[i] != 0xff))
                {
                    break;
                }

                length--;
            }

            return Encoding.UTF8.GetString(buf, 0, length);
        }

        public static IntPtr IncPtr(IntPtr ptr, int offset)
            => IntPtr.Size == 8 ? new IntPtr(ptr.ToInt64() + offset) : new IntPtr(ptr.ToInt32() + offset);

        public static uint IntFromBytes(byte[] buf)
        {
            BinaryPrimitives.TryReadUInt32LittleEndian(buf, out uint value);
            return value;
        }

        public static ushort ShortFromBytes(byte[] buf)
        {
            BinaryPrimitives.TryReadUInt16LittleEndian(buf, out ushort value);
            return value;
        }

        #endregion
    }
}
