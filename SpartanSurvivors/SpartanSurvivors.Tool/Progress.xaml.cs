using System.Windows;

namespace SpartanSurvivors.Tool
{
    /// <summary>
    /// Interaction logic for Progress.xaml
    /// </summary>
    public partial class Progress : Window
    {
        private bool _ignoreClosing = true;

        public Progress()
        {
            InitializeComponent();
            WindowStyle = WindowStyle.ToolWindow;
            Topmost = true;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = _ignoreClosing;
        }

        public void Shutdown()
        {
            _ignoreClosing = false;
            Close();
        }
    }
}
