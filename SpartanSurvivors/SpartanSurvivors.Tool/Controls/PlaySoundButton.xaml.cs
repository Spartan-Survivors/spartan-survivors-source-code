using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for PlaySoundButton.xaml
    /// </summary>
    public partial class PlaySoundButton : UserControl
    {
        private MediaPlayer _mediaPlayer = new MediaPlayer();
        private bool _isPlaying = false;

        public PlaySoundButton()
        {
            InitializeComponent();
        }

        public static DependencyProperty AudioFilePathProperty = DependencyProperty.Register("AudioFilePath", typeof(string), typeof(PlaySoundButton), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        public string AudioFilePath
        {
            get => (string)GetValue(AudioFilePathProperty);
            set => SetValue(AudioFilePathProperty, value);
        }

        private void PlaySound_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_isPlaying)
            {
                Icon.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Icons/Audio/AudioPlayback_16x.png"));
                _mediaPlayer.Stop();
                _isPlaying = false;
            }
            else
            {
                var fullPath = Path.GetFullPath(Path.Combine(@"..\..\Assets\Content", AudioFilePath));
                if (!File.Exists(fullPath)) return;

                _mediaPlayer.Open(new Uri(fullPath));
                _mediaPlayer.Play();
                Icon.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Icons/Audio/AudioMute_16x.png"));
                _isPlaying = true;
                _mediaPlayer.MediaEnded += MediaPlayer_MediaEnded;
            }
        }

        private void MediaPlayer_MediaEnded(object? sender, EventArgs e)
        {
            Icon.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Icons/Audio/AudioPlayback_16x.png"));
            _isPlaying = false;
        }
    }
}
