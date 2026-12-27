using MvvmCross.Exceptions;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using HeartRateWpf.ViewModels;
using System.Threading.Tasks;

namespace HeartRateWpf
{
    public class AppStart : MvxAppStart
    {
		public AppStart(IMvxApplication application, IMvxNavigationService navigationService) 
			: base(application, navigationService)
		{
		}

		protected override Task NavigateToFirstViewModel(object hint = null)
		{
			try
			{
				NavigationService.Navigate<DeviceBlueToothListViewModel>()
					             .GetAwaiter().GetResult();
				return Task.CompletedTask;
			}
			catch (System.Exception exception)
			{
				throw exception.MvxWrap("Problem navigating to ViewModel {0}", typeof(DeviceBlueToothListViewModel).Name);
			}
		}
	}
}
