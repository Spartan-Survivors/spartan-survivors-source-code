using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelTiledSelector.xaml
    /// </summary>
    public partial class LabelTiledSelector : UserControl
    {
        public LabelTiledSelector()
        {
            InitializeComponent();
        }

        public event TextChangedEventHandler TextChanged;

        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(LabelTiledSelector), new FrameworkPropertyMetadata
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

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        private void OnChooseLevel_Button_Click(object sender, RoutedEventArgs e)
        {
            // Get file
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Text != null && Text.Length > 0 ? Path.GetDirectoryName(Path.GetFullPath(Path.Combine(@"..\..\Assets\Content", Text))) : Path.GetFullPath(@"..\..\Assets\Content");
            ofd.Filter = "Tiled|*.tmx|All files (*.*)|*.*";
            if (ofd.ShowDialog() == true)
            {
#if !DEBUG
                var finalPath = Path.GetRelativePath(@"..\..\Assets\Content", ofd.FileName).Replace('\\', '/');
#else
                var finalPath = Path.GetFileName(ofd.FileName);
#endif

                Text = finalPath;
            }
        }

        private void OnOpenTiled_Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindowViewModel.OpenTiled(Text);
        }

        private void OnTextBox_TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextChanged?.Invoke(this, e);
        }
    }
}
