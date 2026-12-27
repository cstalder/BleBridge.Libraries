using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;

namespace BleExplorerMaui;

public partial class MainPage : ContentPage
{
    private readonly IAdapter _adapter;
    private readonly List<IDevice> _devices = new();

    public MainPage()
    {
        InitializeComponent();
        _adapter = CrossBluetoothLE.Current.Adapter;
    }

    private async void OnScanDevicesClicked(object sender, EventArgs e)
    {
        _devices.Clear();
        DevicesCollectionView.ItemsSource = null;

        _adapter.DeviceDiscovered += (s, a) =>
        {
            if (!_devices.Contains(a.Device))
            {
                _devices.Add(a.Device);
            }
        };

        await _adapter.StartScanningForDevicesAsync();

        DevicesCollectionView.ItemsSource = _devices;
    }

    private async void OnDeviceSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is IDevice selectedDevice)
        {
            // 🔥 Voici où ton code va exactement :
            var explorer = new BleGattExplorer();
            await explorer.DiscoverGattAsync(selectedDevice);
        }
    }
}
