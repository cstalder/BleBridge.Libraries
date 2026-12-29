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

            byte flags = data[0];
            int index = 1;
            var m = new CscMeasurement();

            // Bit 0: Wheel Revolution Data Present
            if ((flags & 0x01) != 0)
            {
                if (data.Length < index + 6)
                    return false;

                m.HasWheelData = true;
                m.CumulativeWheelRevolutions = BitConverter.ToUInt32(data, index);
                index += 4;
                m.LastWheelEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 1: Crank Revolution Data Present
            if ((flags & 0x02) != 0)
            {
                if (data.Length < index + 4)
                    return false;

                m.HasCrankData = true;
                m.CumulativeCrankRevolutions = BitConverter.ToUInt16(data, index);
                index += 2;
                m.LastCrankEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            if (index != data.Length)
                return false;

            result = m;
            return true;
        }
    }
}
