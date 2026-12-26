using System;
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
            if ((buf != null) && (buf.Length >= 4))
            {
                return ((uint)((((buf[3] * 0x1000000) +
                                 (buf[2] * 0x10000)) +
                                (buf[1] * 0x100)) + buf[0]));
            }
            return 0;
        }

        public static ushort ShortFromBytes(byte[] buf)
        {
            if ((buf != null) && (buf.Length >= 2))
            {
                return (ushort)((buf[1] * 0x100) + buf[0]);
            }
            return 0;
        }

        #endregion
    }
}
