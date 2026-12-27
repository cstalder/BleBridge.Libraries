using MvvmCross.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;
#if !KETTLER_LOCAL
using BleBridge.Net.InfoStaDev.BleDevice;
using DeviceDiscovery = BleBridge.Net.InfoStaDev.BledDevicesHelper;
#endif
using BleBridge.NET;
using BleBridge.NET.BLEGattService;

namespace HeartRateWpf.ViewModels
{
    public class DeviceBlueToothListViewModel : MvxViewModel, IDeviceBlueToothListViewModel
    {
        //private bool _connected;
        private string _name;
        private int _heartRate;

        public int HeartRate
        {
            get => _heartRate;
            set => SetProperty(ref _heartRate, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public override async Task Initialize()
        {
            await base.Initialize();
            await ConnectToHRMAsync();
        }

        private async Task ConnectToHRMAsync()
        {
            const string sensorName = "KettlerHRM 27104353";
#if KETTLER_LOCAL
            var device = BleBridge.Net.Kettler.BledDevicesHelper.GetBleDeviceByName(sensorName);
#else
            var info = DeviceDiscovery.GetBLEDevices()
                .FirstOrDefault(candidate => candidate.PropertyFriendlyName == sensorName);
            if (info is null)
                return;

            var device = new BLEDevice(info);
#endif
            if (!await device.InitializeAsync())
                return;

            var service = device.Services.OfType<HeartRateService>().FirstOrDefault();
            if (service is null)
                return;

#if !KETTLER_LOCAL
            await service.ConnectAsync();
#endif

            foreach (var characteristic in service.Characteristics.Where(i => i.IsNotifiable))
            {
                // set the appropriate callback function when the descriptor change value
                if (await characteristic.AddNotificationAsync())
                {
                    characteristic.Notification += CharacteristicNotification;
                }
            }
        }

        private void CharacteristicNotification(IntPtr hDevice, IBLEGattCharacteristic characteristic, ushort attributeHandle, byte[] value)
            => HeartRate = value[1];
    }
}
