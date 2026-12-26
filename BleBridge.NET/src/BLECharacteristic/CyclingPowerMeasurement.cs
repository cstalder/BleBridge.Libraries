namespace BleBridge.NET.BLECharacteristic
{
    public class CyclingPowerMeasurement
    {
        #region Public Properties

        public ushort? AccumulatedEnergy { get; set; }

        public ushort? AccumulatedTorque { get; set; }

        public ushort? CumulativeCrankRevolutions { get; set; }

        public uint? CumulativeWheelRevolutions { get; set; }

        public short InstantaneousPower { get; set; }

        public ushort? LastCrankEventTime { get; set; }

        public ushort? LastWheelEventTime { get; set; }

        public byte? PedalPowerBalance { get; set; }

        public short? ExtremeForceMin { get; set; }
        public short? ExtremeForceMax { get; set; }

        #endregion

        // Ajouter d'autres champs optionnels si nécessaires
    }
}
