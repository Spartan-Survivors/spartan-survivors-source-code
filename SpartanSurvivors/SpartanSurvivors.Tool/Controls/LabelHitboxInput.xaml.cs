using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelHitboxInput.xaml
    /// </summary>
    public partial class LabelHitboxInput : UserControl
    {
        public LabelHitboxInput()
        {
            InitializeComponent();
        }

        public class FloatValueChangedEventArgs : EventArgs
        {
            public float X { get; set; }
            public float Y { get; set; }

            public FloatValueChangedEventArgs(float x, float y)
            {
                X = x;
                Y = y;
            }
        }

        public delegate void FloatValueChangedEventHandler(object sender, FloatValueChangedEventArgs e);
        public event FloatValueChangedEventHandler HitboxChanged;

        public static DependencyProperty HitboxXProperty = DependencyProperty.Register("HitboxX", typeof(float), typeof(LabelHitboxInput), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        public static DependencyProperty HitboxYProperty = DependencyProperty.Register("HitboxY", typeof(float), typeof(LabelHitboxInput), new FrameworkPropertyMetadata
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

        public float HitboxX
        {
            get => (float)GetValue(HitboxXProperty);
            set => SetValue(HitboxXProperty, value);
        }

        public float HitboxY
        {
            get => (float)GetValue(HitboxYProperty);
            set => SetValue(HitboxYProperty, value);
        }

        private void HitboxTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (HitboxXTextBox == null || HitboxYTextBox == null || HitboxXTextBox.Text == "" || HitboxYTextBox.Text == "") return;
            var xStr = HitboxXTextBox.Text.Replace(" ", "");
            var yStr = HitboxYTextBox.Text.Replace(" ", "");
            if (xStr.Length == 0 || yStr.Length == 0) return;

            float x = float.NaN;
            try
            {
                x = float.Parse(xStr, CultureInfo.InvariantCulture);
            }
            catch { }

            float y = float.NaN;
            try
            {
                y = float.Parse(yStr, CultureInfo.InvariantCulture);
            }
            catch { }

            if (float.IsNaN(x) || float.IsNaN(y)) return;

            HitboxChanged?.Invoke(this, new FloatValueChangedEventArgs(x, y));
        }
    }
}
