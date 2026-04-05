using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelCheckBox.xaml
    /// </summary>
    public partial class LabelCheckBox : UserControl
    {
        public LabelCheckBox()
        {
            InitializeComponent();
        }

        public class BoolValueChangedEventArgs : EventArgs
        {
            public bool IsChecked { get; set; }

            public BoolValueChangedEventArgs(bool isChecked)
            {
                IsChecked = isChecked;
            }
        }

        public delegate void BoolValueChangedEventHandler(object sender, BoolValueChangedEventArgs e);
        public event BoolValueChangedEventHandler IsCheckedChanged;


        public static DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(LabelCheckBox), new FrameworkPropertyMetadata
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

        public bool IsChecked
        {
            get => (bool)GetValue(IsCheckedProperty);
            set => SetValue(IsCheckedProperty, value);
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            IsCheckedChanged?.Invoke(this, new BoolValueChangedEventArgs(CheckBox.IsChecked ?? false));
        }
    }
}
