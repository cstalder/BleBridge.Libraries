using System;

namespace BleApi.Discover.net.DataContracts
{
    public class BthLeDeviceInfo
    {
        #region Public Properties

        public string DevicePath { get; internal set; }

        public Guid InfoClass { get; internal set; }

        public uint InfoDevInst { get; internal set; }

        public Guid InterfaceClass { get; internal set; }

        public uint InterfaceFlags { get; internal set; }

        public bool IsBatteryService => this.DevicePath.ToLower().Contains("{0000180f-0000-1000-8000-00805f9b34fb}");

        public bool IsCyclingPower => this.DevicePath.ToLower().Contains("{00001818-0000-1000-8000-00805f9b34fb}");

        public bool IsCyclingSpeedAndCadence => this.DevicePath.ToLower().Contains("{00001816-0000-1000-8000-00805f9b34fb}");

        public bool IsDeviceInformationService => this.DevicePath.ToLower().Contains("{0000180a-0000-1000-8000-00805f9b34fb}");

        public bool IsGenericAccessService => this.DevicePath.ToLower().Contains("{00001800-0000-1000-8000-00805f9b34fb}");

        public bool IsHeartRateService => this.DevicePath.ToLower().Contains("{0000180d-0000-1000-8000-00805f9b34fb}");

        public bool IsKETTLERService => this.DevicePath.ToLower().Contains("638af000-7bde-3e25-ffc5-9de9b2a0197a");

        public string PropertyBTAddress { get; internal set; }

        public Guid PropertyBTGUID { get; internal set; }

        public string PropertyBTManufacturer { get; internal set; }

        public string PropertyBTProduct { get; internal set; }

        public Guid PropertyClassGuid { get; internal set; }

        public string PropertyClassName { get; internal set; }

        public Guid PropertyContainerId { get; internal set; }

        public string PropertyDeviceInstanceId { get; internal set; }

        public string PropertyFriendlyName { get; internal set; }

        #endregion
    }
}
