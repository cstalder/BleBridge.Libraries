using BleBridgeExplorerMaui.ViewModels;

namespace BleBridgeExplorerMaui
{
    internal class NinjectModule : Ninject.Modules.NinjectModule
    {
        public override void Load()
        {
            // Contexts

            // DataServices

            // ViewModel
            Bind<IHomePageViewModel>().To<HomePageViewModel>().InTransientScope();

            // Services
        }
    }
}
