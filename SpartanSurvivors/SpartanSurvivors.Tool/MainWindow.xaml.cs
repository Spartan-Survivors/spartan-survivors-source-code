using System.ComponentModel;
using System.Windows;

namespace SpartanSurvivors.Tool
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Load window size and position from the settings at startup
            Width = Properties.Settings.Default.WindowWidth;
            Height = Properties.Settings.Default.WindowHeight;
            Left = Properties.Settings.Default.WindowLeft;
            Top = Properties.Settings.Default.WindowTop;
            Application.Current.MainWindow.WindowState = Properties.Settings.Default.WindowMaximized ? WindowState.Maximized : WindowState.Normal;

            // Track WindowState
            StateChanged += (s, e) =>
            {
                Properties.Settings.Default.WindowMaximized = WindowState == WindowState.Maximized;
            };
        }

        private void Exit_OnClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
                await viewModel.InitializeViewModelAsync();
        }

        private async void MainWindow_OnClosing(object sender, CancelEventArgs e)
        {
            // Save window size in the settings when it's closing
            Properties.Settings.Default.WindowWidth = Width;
            Properties.Settings.Default.WindowHeight = Height;
            Properties.Settings.Default.WindowLeft = Left;
            Properties.Settings.Default.WindowTop = Top;
            Properties.Settings.Default.WindowMaximized = Properties.Settings.Default.WindowMaximized;
            Properties.Settings.Default.Save();

            if (DataContext is MainWindowViewModel viewModel)
                e.Cancel = !await viewModel.ConfirmSave();
        }
    }
}
