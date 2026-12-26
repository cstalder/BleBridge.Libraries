using System;
using System.Runtime.InteropServices;

namespace BleApi.NET
{
    // https://docs.microsoft.com/zh-cn/windows/win32/api/bthledef/ns-bthledef-bth_le_uuid
    [StructLayout(LayoutKind.Explicit)]
    public struct BTH_LE_UUID
    {
        [FieldOffset(0)]
        public Byte IsShortUuid;

        [FieldOffset(4)]
        public ushort ShortUuid;

        [FieldOffset(4)]
        public Guid LongUuid;

        public bool IsShort() => IsShortUuid == 1;

        public override string ToString()
        {
            if (IsShort())
            {
                return this.ShortUuid.ToString("X");
            }

            Guid guid = this.LongUuid;
            return guid.ToString();
        }

        [return: MarshalAs(UnmanagedType.U1)]
        public bool Equal(BTH_LE_UUID b)
        {
            Guid guid;
            if (b.IsShort())
            {
                ushort num = b.ShortUuid;
                guid = Guid.Parse($"{{0000{num:x4}-0000-1000-8000-00805f9b34fb}}");
            }
            else
            {
                guid = b.LongUuid;
            }

            return ((!this.IsShort() ? this.LongUuid : Guid.Parse($"{{0000{this.ShortUuid:x4}-0000-1000-8000-00805f9b34fb}}")) == guid);
        }

        public static BTH_LE_UUID FromShort(ushort id)
        {
            BTH_LE_UUID bleuuid = new BTH_LE_UUID
            {
                IsShortUuid = 1,
                ShortUuid = id
            };
            Guid guid = Guid.Parse($"{{0000{id:x4}-0000-1000-8000-00805f9b34fb}}");
            bleuuid.LongUuid = guid;
            return bleuuid;
        }

        public static BTH_LE_UUID FromLong(Guid id)
        {
            BTH_LE_UUID bleuuid = new BTH_LE_UUID
            {
                IsShortUuid = 0
            };
            Guid guid = id;
            bleuuid.LongUuid = guid;
            string str = id.ToString().Substring(4, 4);
            bleuuid.ShortUuid = Convert.ToUInt16(str, 0x10);
            return bleuuid;
        }

        public static BTH_LE_UUID Create(BTH_LE_UUID u)
        {
            if (u.IsShort())
                return FromShort(u.ShortUuid);
            return FromLong(u.LongUuid);
        }
    }
}
