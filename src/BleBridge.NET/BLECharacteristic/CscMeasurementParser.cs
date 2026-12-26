using System;

namespace BleBridge.NET.BLECharacteristic
{
    public static class CscMeasurementParser
    {
        public static bool TryParse(byte[] data, out CscMeasurement? result)
        {
            result = null;

            if (data == null || data.Length < 2)
                return false;

            int index = 0;
            ushort flags = BitConverter.ToUInt16(data, index);
            index += 2;

            var m = new CscMeasurement();

            // Bit 0: Wheel Revolution Data Present
            if ((flags & 0x01) != 0)
            {
                if (data.Length >= index + 6)
                {
                    m.HasWheelData = true;
                    m.CumulativeWheelRevolutions = BitConverter.ToUInt32(data, index);
                    index += 4;
                    m.LastWheelEventTime = BitConverter.ToUInt16(data, index);
                    index += 2;
                }
            }

            // Bit 1: Crank Revolution Data Present
            if ((flags & 0x02) != 0)
            {
                if (data.Length >= index + 4)
                {
                    m.HasCrankData = true;
                    m.CumulativeCrankRevolutions = BitConverter.ToUInt16(data, index);
                    index += 2;
                    m.LastCrankEventTime = BitConverter.ToUInt16(data, index);
                    index += 2;
                }
            }

            result = m;
            return true;
        }
    }
}
