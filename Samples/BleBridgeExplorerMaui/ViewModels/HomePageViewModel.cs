using System.Collections.ObjectModel;
using BleApi.Discover.net;
using BleBridge.NET;
using BleBridgeExplorerMaui.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BleBridgeExplorerMaui.ViewModels;

internal class HomePageViewModel : ObservableObject, IHomePageViewModel
{
    public HomePageViewModel()
    {
        BleDevices = new ObservableCollection<DeviceModel>();
    }
    public async Task InitializeAsync()
    {
        try
        {
            await Task.Run(() => BledDevicesHelper.GetBluetoothLightEnergieDevices()
                                                  .ForEach(c => BleDevices.Add(new DeviceModel(c))));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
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
