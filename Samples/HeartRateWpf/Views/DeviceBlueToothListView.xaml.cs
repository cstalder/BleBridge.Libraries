using MvvmCross.Platforms.Wpf.Presenters.Attributes;
using MvvmCross.Platforms.Wpf.Views;
using MvvmCross.ViewModels;
using HeartRateWpf.ViewModels;

namespace HeartRateWpf.Views
{
    /// <summary>
    /// Interaction logic for DeviceBlueToothListView.xaml
    /// </summary>
    [MvxContentPresentation]
    [MvxViewFor(typeof(DeviceBlueToothListViewModel))]
    public partial class DeviceBlueToothListView : MvxWpfView
    {
        public DeviceBlueToothListView()
        {
            InitializeComponent();
        }
    }
}
