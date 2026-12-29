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
                if (index >= data.Length)
                    throw new ArgumentException("Missing pedal power balance.", nameof(data));
                measurement.PedalPowerBalance = data[index++];
            }

            // Bit 2: Accumulated Torque Present
            if ((flags & (1 << 2)) != 0)
            {
                measurement.AccumulatedTorque = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 4: Wheel Revolution Data Present
            if ((flags & (1 << 4)) != 0)
            {
                measurement.CumulativeWheelRevolutions = BitConverter.ToUInt32(data, index);
                index += 4;
                measurement.LastWheelEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 5: Crank Revolution Data Present
            if ((flags & (1 << 5)) != 0)
            {
                measurement.CumulativeCrankRevolutions = BitConverter.ToUInt16(data, index);
                index += 2;
                measurement.LastCrankEventTime = BitConverter.ToUInt16(data, index);
                index += 2;
            }

            // Bit 6: Extreme Force Magnitudes Present
            if ((flags & (1 << 6)) != 0)
            {
                measurement.ExtremeForceMax = BitConverter.ToInt16(data, index);
                measurement.ExtremeForceMin = BitConverter.ToInt16(data, index + 2);
                index += 4;
            }

            // Skip fields not exposed by the model before reading accumulated energy.
            if ((flags & (1 << 7)) != 0) index += 4; // Extreme torque magnitudes
            if ((flags & (1 << 8)) != 0) index += 3; // Packed angles
            if ((flags & (1 << 9)) != 0) index += 2; // Top dead spot
            if ((flags & (1 << 10)) != 0) index += 2; // Bottom dead spot
            if (index > data.Length)
                throw new ArgumentException("Truncated cycling power measurement.", nameof(data));

            if ((flags & (1 << 11)) != 0)
                measurement.AccumulatedEnergy = BitConverter.ToUInt16(data, index);

            return measurement;
        }
    }
}
