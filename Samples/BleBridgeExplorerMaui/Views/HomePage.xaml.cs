using BleBridgeExplorerMaui.ViewModels;

namespace BleBridgeExplorerMaui.Views;

public partial class HomePage : ContentPage
{
    private readonly IHomePageViewModel _viewModel;

    public HomePage() : this(App.Resolve<IHomePageViewModel>()) { }

    public HomePage(IHomePageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += OnLoaded;
        Appearing += OnAppearing;
    }

    private async void OnLoaded(object sender, EventArgs e)
    {
        Loaded -= OnLoaded; // ❗évite les appels multiples si la page est rechargée
        await _viewModel.InitializeAsync();
    }

    private async void OnAppearing(object sender, EventArgs e)
    {
        await _viewModel.OnAppearingAsync();
    }
}