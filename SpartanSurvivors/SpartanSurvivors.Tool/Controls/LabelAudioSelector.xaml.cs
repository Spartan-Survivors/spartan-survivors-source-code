using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelAudioSelector.xaml
    /// </summary>
    public partial class LabelAudioSelector : UserControl
    {
        public LabelAudioSelector()
        {
            InitializeComponent();
        }

        public event TextChangedEventHandler TextChanged;

        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(LabelAudioSelector), new FrameworkPropertyMetadata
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
            set
            {
                SetValue(TextProperty, value);
                if (Path.GetExtension(Text) == ".mp3")
                    PlayButton.IsEnabled = true;
                else
                    PlayButton.IsEnabled = false;
            }
        }

        private void OnChooseFile_Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog();
        }

        public void OpenFileDialog()
        {
            // Get file
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Text != null && Text.Length > 0 ? Path.GetDirectoryName(Path.GetFullPath(Path.Combine(@"..\..\Assets\Content", Text))) : Path.GetFullPath(@"..\..\Assets\Content");

            ofd.Filter = "mp3|*.mp3|All files (*.*)|*.*";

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

        private void OnTextBox_TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Text = TextBox.Text;
            TextChanged?.Invoke(this, e);
        }
    }
}
