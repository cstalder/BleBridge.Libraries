using HeartMonitor.ViewModels;

namespace HeartMonitor
{
    internal class NinjectModule : Ninject.Modules.NinjectModule
    {
        public override void Load()
        {
            // Contexts

            // DataServices

            // ViewModel
            Bind<HeartMonitorViewModel>().ToSelf();

            // Services
        }
    }
}
