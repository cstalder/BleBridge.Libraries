using System.Collections.Generic;

namespace BleBridge.NET.BLEProfile
{
    public class GattProfile
    {
        #region Public Constructors

        public GattProfile()
        {
            Services = new List<BLEGattService.BLEGattService>();
        }

        #endregion

        #region Public Properties

        public List<BLEGattService.BLEGattService> Services { get; set; }

        #endregion
    }
}
