using BleBridge.NET.BLEGattService;

namespace BleBridge.NET.BLEProfile;

public class GattHeartRateProfile : GattProfile
{
    #region Public Constructors

    public GattHeartRateProfile(HeartRateService heartRateService, DeviceInformationService? deviceInformationService)
        : base()
    {
        Services.Add(heartRateService);
        HeartRateService = heartRateService;
        if (deviceInformationService != null)
        {
            DeviceInformationService = deviceInformationService;
            Services.Add(deviceInformationService);
        }
    }

    #endregion

    #region Private Properties

    public DeviceInformationService DeviceInformationService { get; }

    public HeartRateService HeartRateService { get; }

    #endregion
}
