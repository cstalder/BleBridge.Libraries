using BleBridge.NET;

namespace BleBridgeExplorerMaui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNavigateHome(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("HomePage");
        }

        ////private readonly List<BthLeDeviceInfo> _devices = new();

        ////public MainPage()
        ////{
        ////    InitializeComponent();
        ////}

        ////private async void OnScanDevicesClicked(object sender, EventArgs e)
        ////{
        ////    _devices.Clear();
        ////    _devices.AddRange(WindowsBleDeviceEnumerator.EnumerateBluetoothLeDevices());

        ////    ////_adapter.DeviceDiscovered += (s, a) =>
        ////    ////{
        ////    ////    if (!_devices.Contains(a.Device))
        ////    ////    {
        ////    ////        _devices.Add(a.Device);
        ////    ////    }
        ////    ////};

        ////    ////await _adapter.StartScanningForDevicesAsync();

        ////    DevicesCollectionView.ItemsSource = _devices;
        ////}

        ////private void OnDeviceSelected(object sender, SelectionChangedEventArgs e)
        ////{
        ////    ////if (e.CurrentSelection.FirstOrDefault() is IDevice selectedDevice)
        ////    ////{
        ////    ////    // 🔥 Voici où ton code va exactement :
        ////    ////    var explorer = new BleGattExplorer();
        ////    ////    await explorer.DiscoverGattAsync(selectedDevice);
        ////    ////}
        ////}
    }

}
