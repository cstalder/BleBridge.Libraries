namespace BleBridge.NET.BLECharacteristic
{
    public class CscMeasurement
    {
        public bool HasWheelData { get; set; }
        public uint? CumulativeWheelRevolutions { get; set; }
        public ushort? LastWheelEventTime { get; set; }

        public bool HasCrankData { get; set; }
        public ushort? CumulativeCrankRevolutions { get; set; }
        public ushort? LastCrankEventTime { get; set; }
    }
}
