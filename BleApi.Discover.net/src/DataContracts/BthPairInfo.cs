namespace BleApi.Discover.net.DataContracts
{
    public class BthPairInfo
    {
        #region Private Fields

        private readonly BthDeviceInfo _bthDeviceInfo;
        private readonly BthLeDeviceInfo _bthLeDeviceInfo;

        #endregion

        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BthPairInfo" /> class.
        /// </summary>
        /// <param name="bthDeviceInfo">The BTH device information.</param>
        /// <param name="bthLeDeviceInfo">The BTH le device information.</param>
        public BthPairInfo(BthDeviceInfo bthDeviceInfo, BthLeDeviceInfo bthLeDeviceInfo)
        {
            _bthDeviceInfo = bthDeviceInfo;
            _bthLeDeviceInfo = bthLeDeviceInfo;
        }

        #endregion

        #region Public Properties

        public BthDeviceInfo BthDeviceInfo => _bthDeviceInfo;

        public BthLeDeviceInfo BthLeDeviceInfo => _bthLeDeviceInfo;

        #endregion
    }
}
