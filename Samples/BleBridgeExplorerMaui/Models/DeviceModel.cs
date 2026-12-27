using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using BleApi.Discover.net.DataContracts;
using BleBridge.NET.BleDevice;
using BleBridge.Net.InfoStaDev.BleDevice;

namespace BleBridgeExplorerMaui.Models
{
    public partial class BleService : ObservableObject
    {
        [ObservableProperty] private string _name; 
        [ObservableProperty] private Guid _uuid;
    }

    public class DeviceModel : ObservableObject
    {
        private readonly BthLeDeviceInfo _info;
        private readonly BLEDevice _device;
        private readonly ObservableCollection<BleService> _serviceNames = new ObservableCollection<BleService>();

        public DeviceModel(BthLeDeviceInfo info)
        {
            _info = info;
            _device = new BLEDevice(info);
        }

        public string Name => _info.PropertyFriendlyName;

        public string Address => _info.PropertyBTAddress;

        public ObservableCollection<BleService> ServiceNames => _serviceNames;

        public async Task InitializeAsync()
        {
            await _device.InitializeAsync();
            _device.Services.ForEach(s =>
            {
                _serviceNames.Add(new BleService() { Name = s.Name, Uuid = s.CharacteristicUuid });
            });
        }
    }
}
