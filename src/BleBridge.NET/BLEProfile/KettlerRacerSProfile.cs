using System;
using System.Linq;
using BleBridge.NET.BleDevice;
using BleBridge.NET.BLEGattService;

namespace BleBridge.NET.BLEProfile;

public sealed class KettlerRacerSProfile : GattProfile
{
    private KettlerRacerSProfile(IBLEDevice device, KETTLERService kettlerService)
    {
        KettlerService = kettlerService;
        DeviceInformation = device.Services.OfType<DeviceInformationService>().FirstOrDefault();
        CyclingPower = device.Services.OfType<CyclingPowerService>().FirstOrDefault();
        CyclingSpeedAndCadence = device.Services.OfType<CyclingSpeedAndCadenceService>().FirstOrDefault();

        Services.Add(KettlerService);
        if (DeviceInformation is not null)
            Services.Add(DeviceInformation);
        if (CyclingPower is not null)
            Services.Add(CyclingPower);
        if (CyclingSpeedAndCadence is not null)
            Services.Add(CyclingSpeedAndCadence);
    }

    public KETTLERService KettlerService { get; }
    public DeviceInformationService? DeviceInformation { get; }
    public CyclingPowerService? CyclingPower { get; }
    public CyclingSpeedAndCadenceService? CyclingSpeedAndCadence { get; }

    public static KettlerRacerSProfile? FromDevice(IBLEDevice device)
    {
        if (device is null)
            throw new ArgumentNullException(nameof(device));

        var kettlerService = device.Services.OfType<KETTLERService>().FirstOrDefault();
        return kettlerService is null ? null : new KettlerRacerSProfile(device, kettlerService);
    }
}
