using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;
using HeartMonitorViewModel = HeartMonitor.ViewModels.HeartMonitorViewModel;

namespace HeartMonitor.Views
{
    public partial class TrainingView : Window
    {
        private readonly HeartMonitorViewModel _viewModel;

        public TrainingView(HeartMonitorViewModel heartMonitorViewModel)
        {
            InitializeComponent();
            DataContext = heartMonitorViewModel;
            _viewModel = heartMonitorViewModel;
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.InitializeAsync();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var pulse = new DoubleAnimation
            {
                From = 1.0,
                To = 1.2,
                Duration = TimeSpan.FromMilliseconds(300),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            HeartBeatTransform.BeginAnimation(ScaleTransform.ScaleXProperty, pulse);
            HeartBeatTransform.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
        }
    }
}
