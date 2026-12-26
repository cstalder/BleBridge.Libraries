using System;
using System.Collections.Generic;
using System.Text;

namespace BleBridge.NET.BLECharacteristic
{
    public class CscFeature
    {
        public bool SupportsWheel { get; set; }
        public bool SupportsCrank { get; set; }
        public bool SupportsMultipleSensorLocations { get; set; }

        public static CscFeature Parse(byte[] data)
        {
            if (data == null || data.Length < 2)
                throw new ArgumentException("CSC Feature must be 2 bytes");

            ushort flags = BitConverter.ToUInt16(data, 0);

            return new CscFeature
            {
                SupportsWheel = (flags & (1 << 0)) != 0,
                SupportsCrank = (flags & (1 << 1)) != 0,
                SupportsMultipleSensorLocations = (flags & (1 << 2)) != 0
            };
        }
    }
}
