using System.Windows;
using HeartMonitor.ViewModels;
using HeartMonitor.Views;
using Ninject;

namespace HeartMonitor
{
    public partial class App : Application
    {
        #region Private Fields

        private IKernel _kernel;

        #endregion

        #region Protected Methods

        public App()
        {
            _kernel = new StandardKernel(new NinjectModule());

            var viewModel = _kernel.Get<HeartMonitorViewModel>();
            var window = new TrainingView(viewModel);
            window.Show();
        }

        #endregion
    }
}
