using System;

namespace BleBridge.NET.BLEGattService
{
    public class RunningSpeedAndCadenceService : BLEGattService
    {
        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("00001814-0000-1000-8000-00805f9b34fb");

        #endregion

        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HeartRateService" /> class.
        /// </summary>
        public RunningSpeedAndCadenceService(IService service)
            : base(service, true)
        {
        }

        #endregion

        #region Public Properties

        public override string Name => "Running Speed and Cadence";


        #endregion
    }
}
