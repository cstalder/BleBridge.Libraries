using System;

namespace BleBridge.NET.BLECharacteristic
{
    public static class CyclingPowerMeasurementParser
    {
        public static CyclingPowerMeasurement Parse(byte[] data)
        {
            int index = 0;
            ushort flags = BitConverter.ToUInt16(data, index);
            index += 2;

            var measurement = new CyclingPowerMeasurement
            {
                InstantaneousPower = BitConverter.ToInt16(data, index)
            };
            index += 2;

            // Bit 0: Pedal Power Balance Present
            if ((flags & (1 << 0)) != 0)
            {
                measurement.PedalPowerBalance = data[index++];
            }

            // Bit 1: Accumulated Torque Present
            if ((flags & (1 << 1)) != 0)
            {
                measurement.AccumulatedTorque = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 2: Wheel Revolution Data Present
            if ((flags & (1 << 2)) != 0)
            {
                measurement.CumulativeWheelRevolutions = BitConverter.ToUInt32(data, index);
                index += 4;
                measurement.LastWheelEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 3: Crank Revolution Data Present
            if ((flags & (1 << 3)) != 0)
            {
                measurement.CumulativeCrankRevolutions = BitConverter.ToUInt16(data, index);
                index += 2;
                measurement.LastCrankEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 4: Extreme Force Magnitudes Present
            if ((flags & (1 << 4)) != 0)
            {
                if (data.Length >= index + 4)
                {
                    measurement.ExtremeForceMin = BitConverter.ToInt16(data, index);
                    index += 2;
                    measurement.ExtremeForceMax = BitConverter.ToInt16(data, index);
                    index += 2;
                }
            }

            // Bit 9: Accumulated Energy Present
            if ((flags & (1 << 9)) != 0)
            {
                measurement.AccumulatedEnergy = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Autres champs optionnels (bits 4–8) peuvent être ajoutés ici si nécessaires

            return measurement;
        }
    }
}
