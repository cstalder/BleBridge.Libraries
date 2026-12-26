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
            short num;
            byte[] buffer = await _heartRateMeasurementCharacteristic.GetValueAsync(true);
            if ((byte)(buffer[0] & 1) != 0)
            {
                num = (short)(buffer[1] * 0x100 + buffer[2]);
            }
            else
            {
                num = buffer[1];
            }

            return num;
        }

        /// <summary>
        /// Gets the pulse.
        /// </summary>
        /// <value>
        /// The pulse.
        /// </value>
        public async Task<short> SensorLocationAsync()
        {
            short num;
            byte[] buffer = await _bodySensorLocationCharacteristic.GetValueAsync(true);
            if ((byte)(buffer[0] & 1) != 0)
            {
                num = (short)(buffer[1] * 0x100 + buffer[2]);
            }
            else
            {
                num = buffer[1];
            }

            return num;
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
