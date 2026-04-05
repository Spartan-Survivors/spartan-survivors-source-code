using System.Windows;

namespace SpartanSurvivors.Tool.Views.UI
{
    /// <summary>
    /// Interaction logic for UIWindow.xaml
    /// </summary>
    public partial class UIWindow : Window
    {
        public UIWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
}
