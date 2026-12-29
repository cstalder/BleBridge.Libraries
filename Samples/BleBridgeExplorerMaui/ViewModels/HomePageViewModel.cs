using System.Collections.ObjectModel;
using InTheHand.Bluetooth;
using BleBridgeExplorerMaui.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BleBridgeExplorerMaui.ViewModels;

internal class HomePageViewModel : ObservableObject, IHomePageViewModel
{
    public HomePageViewModel()
    {
        BleDevices = new ObservableCollection<DeviceModel>();
    }
    private string _scanStatus = string.Empty;
    public string ScanStatus
    {
        get => _scanStatus;
        private set => SetProperty(ref _scanStatus, value);
    }

    public async Task InitializeAsync()
    {
        ScanStatus = "Recherche des appareils Bluetooth…";
        try
        {
            var devices = await Bluetooth.ScanForDevicesAsync();
            BleDevices.Clear();
            foreach (var device in devices)
                BleDevices.Add(new DeviceModel(device));
            ScanStatus = BleDevices.Count == 0 ? "Aucun appareil détecté." : string.Empty;
        }
        catch (Exception e)
        {
            ScanStatus = $"Échec de la recherche Bluetooth : {e.Message}";
        }

        OnPropertyChanged(nameof(BleDevices));
    }

    public  Task OnAppearingAsync()
    {
        OnPropertyChanged(nameof(BleDevices));
        return Task.CompletedTask;
    }

    public void StartDiscover()
    {
    }


    public ObservableCollection<DeviceModel> BleDevices { get; }
}
