using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelSlider.xaml
    /// </summary>
    public partial class LabelSlider : UserControl
    {
        public LabelSlider()
        {
            InitializeComponent();
        }

        public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(LabelSlider), new FrameworkPropertyMetadata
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

        private double _minimum;
        public double Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                Slider.Minimum = _minimum;
            }
        }

        private double _maximum;
        public double Maximum
        {
            get => _maximum;
            set
            {
                _maximum = value;
                Slider.Maximum = _maximum;
            }
        }

        private double _tickFrequency;
        public double TickFrequency
        {
            get => _tickFrequency;
            set
            {
                _tickFrequency = value;
                Slider.TickFrequency = _tickFrequency;
            }
        }

        private bool _isSnapToTickEnabled;
        public bool IsSnapToTickEnabled
        {
            get => _isSnapToTickEnabled;
            set
            {
                _isSnapToTickEnabled = value;
                Slider.IsSnapToTickEnabled = _isSnapToTickEnabled;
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

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
    }
}
