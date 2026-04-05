using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelFileSelector.xaml
    /// </summary>
    public partial class LabelFileSelector : UserControl
    {
        public LabelFileSelector()
        {
            InitializeComponent();
        }

        public event TextChangedEventHandler TextChanged;

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            "Text", typeof(string), typeof(LabelFileSelector), new FrameworkPropertyMetadata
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

        private string _extension;
        public string Extension
        {
            get => _extension;
            set => _extension = value;
        }

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        private void OnChoose_Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog();
        }

        public void OpenFileDialog()
        {
            var openFileDialog = new OpenFileDialog
            {
                InitialDirectory = !string.IsNullOrEmpty(Text)
                    ? Path.GetDirectoryName(Path.GetFullPath(Path.Combine("..\\..\\Assets\\Content", Text)))
                    : Path.GetFullPath("..\\..\\Assets\\Content")
            };

            // Apply file filter
            if (!string.IsNullOrWhiteSpace(Extension))
            {
                openFileDialog.Filter = $"{Extension}|All files (*.*)|*.*";
            }
            else
            {
                openFileDialog.Filter = "All files (*.*)|*.*";
            }

            if (openFileDialog.ShowDialog() == true)
            {
#if !DEBUG
                var finalPath = Path.GetRelativePath("..\\..\\Assets\\Content", openFileDialog.FileName).Replace('\\', '/');
#else
                var finalPath = Path.GetFileName(openFileDialog.FileName);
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
