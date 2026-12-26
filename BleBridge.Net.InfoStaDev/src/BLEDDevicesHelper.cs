using System;
using System.Collections.Generic;
using System.Linq;
using BleApi.Discover.net;
using BleApi.Discover.net.DataContracts;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InfoStaDev.BleDevice;

namespace BleBridge.Net.InfoStaDev
{
    public class BledDevicesHelper
    {
        #region Private Fields

        private static readonly Guid GUID_BLUETOOTHLE_DEVICE_INTERFACE =            new Guid("{781AEE18-7733-4CE4-ADD0-91F41C67B592}");
        //private static readonly Guid GUID_BLUETOOTH_GATT_SERVICE_DEVICE_INTERFACE = new Guid("{6E3BB679-4372-40C8-9EAA-4509DF260CD}");
        #endregion

        #region Public Static Methods

        public static List<BthLeDeviceInfo> GetBLEDevicesByGuid(Guid interfaceId) => SetupApiHelper.GetAllBLEDevices(interfaceId).ToList();

        public static List<BthLeDeviceInfo> GetBLEDevices() => GetBLEDevicesByGuid(GUID_BLUETOOTHLE_DEVICE_INTERFACE);

        public static IBLEDevice GetBledDevices(string name)
        {
            var list = GetBLEDevices();
            var info = list.FirstOrDefault(l => l.PropertyFriendlyName == name);
            return new BLEDevice(info);
        }

        #endregion
    }
}
