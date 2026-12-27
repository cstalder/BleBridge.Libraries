using MvvmCross.ViewModels;

namespace HeartRateWpf.ViewModels
{
    public interface IDeviceBlueToothListViewModel : IMvxViewModel
    {
        int HeartRate { get; set; }
        string Name { get; set; }
    }
}
