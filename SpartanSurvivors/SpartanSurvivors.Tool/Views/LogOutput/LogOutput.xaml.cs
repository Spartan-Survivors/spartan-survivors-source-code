using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    public partial class LogOutput : UserControl
    {
        public LogOutput()
        {
            InitializeComponent();
        }

        private void OnLogOutput_TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            textBox?.ScrollToEnd();
        }
    }
}
