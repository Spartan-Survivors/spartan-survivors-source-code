using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for LabelSpriteFactorySelector.xaml
    /// </summary>
    public partial class LabelSpriteFactorySelector : UserControl
    {
        public LabelSpriteFactorySelector()
        {
            InitializeComponent();
        }

        public event TextChangedEventHandler TextChanged;

        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(LabelSpriteFactorySelector), new FrameworkPropertyMetadata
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

        private bool _allowPNG;
        public bool AllowPNG
        {
            get => _allowPNG;
            set
            {
                _allowPNG = value;
            }
        }

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set
            {
                SetValue(TextProperty, value);
                if (Path.GetExtension(Text) == ".sf")
                    SFButton.IsEnabled = true;
                else
                    SFButton.IsEnabled = false;
            }
        }

        private void OnChooseSprite_Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog();
        }

        public void OpenFileDialog()
        {
            // Get file
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = Text != null && Text.Length > 0 ? Path.GetDirectoryName(Path.GetFullPath(Path.Combine(@"..\..\Assets\Content", Text))) : Path.GetFullPath(@"..\..\Assets\Content");

            if (AllowPNG)
                ofd.Filter = "SpriteFactory or PNG|*.sf;*.png|All files (*.*)|*.*";
            else
                ofd.Filter = "SpriteFactory|*.sf|All files (*.*)|*.*";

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

        private void OnOpenSpriteFactorySprite_Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindowViewModel.OpenSpriteFactory(Text);
        }

        private void OnTextBox_TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Text = TextBox.Text;
            TextChanged?.Invoke(this, e);
        }
    }
}
