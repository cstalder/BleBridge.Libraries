using Ninject;

namespace BleBridgeExplorerMaui
{
    public partial class App : Application
    {
        private static IKernel _kernel;
        public static T Resolve<T>() => _kernel.Get<T>();

        public App()
        {
            InitializeComponent();

            // 🔁 Chargement de tous les modules Ninject (graphique + data access)
            _kernel = new StandardKernel(new NinjectModule());

            // Résolution de la page d'accueil avec son ViewModel injecté
            MainPage = _kernel.Get<AppShell>();
        }
    }
}