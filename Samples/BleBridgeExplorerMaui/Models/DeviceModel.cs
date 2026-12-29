using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using BleBridge.Net.InTheHand.BluetoothLE.BleDevice;
using InTheHand.Bluetooth;
using CommunityToolkit.Mvvm.Input;

namespace BleBridgeExplorerMaui.Models
{
    public partial class BleService : ObservableObject
    {
        [ObservableProperty] private string _name; 
        [ObservableProperty] private Guid _uuid;
    }

    public partial class DeviceModel : ObservableObject
    {
        private readonly BluetoothDevice _device;
        private readonly ObservableCollection<BleService> _serviceNames = new ObservableCollection<BleService>();

        public DeviceModel(BluetoothDevice device)
        {
            _device = device;
        }

        public string Name => string.IsNullOrWhiteSpace(_device.Name) ? "Sans nom" : _device.Name;

        public string Address => _device.Id.ToString();

        public ObservableCollection<BleService> ServiceNames => _serviceNames;

        [ObservableProperty] private string _status = string.Empty;

        [RelayCommand]
        private async Task LoadServicesAsync()
        {
            Status = "Lecture des services…";
            _serviceNames.Clear();
            try
            {
                using var device = new BleDeviceInTheHand(_device);
                await device.InitializeAsync();
                foreach (var service in device.Services)
                    _serviceNames.Add(new BleService { Name = service.Name, Uuid = service.CharacteristicUuid });

                Status = _serviceNames.Count == 0 ? "Aucun service trouvé." : string.Empty;
            }
            catch (Exception ex)
            {
                Status = ex.Message;
            }
        }
    }
}
