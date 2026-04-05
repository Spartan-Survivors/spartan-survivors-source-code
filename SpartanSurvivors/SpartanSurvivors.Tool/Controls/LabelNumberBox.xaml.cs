using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelNumberBox.xaml
    /// </summary>
    public partial class LabelNumberBox : UserControl
    {
        public LabelNumberBox()
        {
            InitializeComponent();
            Unit = string.Empty;
        }

        public event TextChangedEventHandler TextChanged;

        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(double), typeof(LabelNumberBox), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        private string _label;
        public string Label
        {
            get => _label;
            set
            {
                _label = value;
                LabelTextBlock.Text = _label;
            }
        }

        private string _unit;
        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;

                if (_unit == string.Empty)
                    UnitTextBlock.Visibility = Visibility.Collapsed;
                else
                    UnitTextBlock.Visibility = Visibility.Visible;

                UnitTextBlock.Text = _unit;
            }
        }

        public double Text
        {
            get => (double)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        private void OnTextBox_TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var str = TextBox.Text.Replace(" ", "");
            if (str.Length == 0) return;

            try
            {
                Text = double.Parse(str, CultureInfo.InvariantCulture);
            }
            catch { }
            TextChanged?.Invoke(this, e);
        }
    }
}
