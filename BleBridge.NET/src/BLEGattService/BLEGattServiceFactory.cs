
using System;

namespace BleBridge.NET.BLEGattService
{
    public class BLEGattServiceFactory
    {
        public static BLEGattService Factory(IService service)
        {
            Guid uuid = service.CharacteristicUuid;
            if (uuid == HeartRateService.CharacteristicUuid)
            {
                return new HeartRateService(service);
            }
            if (uuid == GenericAccessService.CharacteristicUuid)
            {
                return new GenericAccessService(service);
            }
            if (uuid == GenericAttributeService.CharacteristicUuid)
            {
                return new GenericAttributeService(service);
            }
            if (uuid == RunningSpeedAndCadenceService.CharacteristicUuid)
            {
                return new RunningSpeedAndCadenceService(service);
            }
            if (uuid == CyclingSpeedAndCadenceService.CharacteristicUuid)
            {
                return new CyclingSpeedAndCadenceService(service);
            }
            if (uuid == CyclingPowerService.CharacteristicUuid)
            {
                return new CyclingPowerService(service);
            }
            if (uuid == KETTLERService.CharacteristicUuid)
            {
                return new KETTLERService(service);
            }
            if (uuid == DeviceInformationService.CharacteristicUuid)
            {
                return new DeviceInformationService(service);
            }
            if (uuid == BatteryService.CharacteristicUuid)
            {
                return new BatteryService(service);
            }
            else
            {
                return new BLEGattService(service);
            }
        }
    }
}
