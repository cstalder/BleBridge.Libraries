using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BleBridgeExplorerMaui.Models;

namespace BleBridgeExplorerMaui.ViewModels
{
    public interface IHomePageViewModel
    {
        ObservableCollection<DeviceModel> BleDevices { get; }

        Task InitializeAsync();

        Task OnAppearingAsync();
    }
}
