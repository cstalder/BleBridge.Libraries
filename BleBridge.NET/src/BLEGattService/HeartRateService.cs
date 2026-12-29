using BleApi.NET;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BleBridge.NET.BLEGattService
{
    public class HeartRateService : BLEGattService
    {
        private IBLEGattCharacteristic _heartRateMeasurementCharacteristic;
        private IBLEGattCharacteristic _bodySensorLocationCharacteristic;

        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("0000180d-0000-1000-8000-00805f9b34fb");

        #endregion

        // to check if needded
        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HeartRateService" /> class.
        /// </summary>
        /// <param name="devicePath">The device path.</param>
        public HeartRateService(IService service)
            : base(service, true)
        {
        }

        #endregion

        #region Public Properties

        public override string Name => "Heart Rate Service";

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets the pulse.
        /// </summary>
        /// <value>
        /// The pulse.
        /// </value>
        public async Task<short> PulseAsync()
        {
            var buffer = await _heartRateMeasurementCharacteristic.GetValueAsync(true);
            return ParsePulse(buffer);
        }

        internal static short ParsePulse(byte[] buffer)
        {
            if (buffer == null || buffer.Length < 2)
                throw new FormatException("Missing heart rate value.");
            if ((buffer[0] & 1) == 0)
                return buffer[1];
            if (buffer.Length < 3)
                throw new FormatException("Incomplete 16-bit heart rate.");

            return checked((short)(buffer[1] | (buffer[2] << 8)));
        }

        public async Task<short> SensorLocationAsync()
        {
            if (_bodySensorLocationCharacteristic == null)
                throw new NotSupportedException("Body sensor location is unavailable.");

            var buffer = await _bodySensorLocationCharacteristic.GetValueAsync(true);
            return ParseSensorLocation(buffer);
        }

        internal static short ParseSensorLocation(byte[] buffer)
        {
            if (buffer == null || buffer.Length != 1)
                throw new FormatException("Expected one byte for body sensor location.");

            return buffer[0];
        }

        protected override async Task LoadCharacteristicsAsync()
        {
            await base.LoadCharacteristicsAsync();

            _heartRateMeasurementCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == AllGattCharacteristics.HeartRateMeasurement);
            _bodySensorLocationCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == AllGattCharacteristics.BodySensorLocation);
        }
        

        #endregion
    }
}
