using ColorPicker;
using SpartanSurvivors.Tool.Models;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SpartanSurvivors.Tool.Views
{
    public partial class SceneDialog : UserControl, IAssetEditor
    {
        private readonly SpartanSurvivorsToolViewModel ProjectContext;
        public Scene Scene { get; private set; }

        private Wave _selectedItem;

        // IAssetEditor
        public string Guid { get => Scene.StringId; }

        public SceneDialog(SpartanSurvivorsToolViewModel project, Scene scene)
        {
            InitializeComponent();
            ProjectContext = project;
            DataContext = this;

            Scene = scene;

            // Init color picker
            UpdateWeatherColorPicker();

            // Subscribe to collection changes
            //scene.Waves.CollectionChanged += ProjectWaves_CollectionChanged;
        }

        private void ProjectWaves_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Save the index of the selected item before refresh
            //int selectedIndex = WavesListView.SelectedIndex;

            // Refresh the ListView
            /*WavesListView.Items.Refresh();

            // Restore selection using index
            if (selectedIndex >= 0 && selectedIndex < WavesListView.Items.Count)
            {
                WavesListView.SelectedIndex = selectedIndex;

                // Delay restoring focus to ensure UI is refreshed
                Dispatcher.InvokeAsync(() =>
                {
                    ListViewItem newFocusedItem = WavesListView.ItemContainerGenerator.ContainerFromIndex(selectedIndex) as ListViewItem;
                    newFocusedItem?.Focus(); // Restore the blue border
                }, DispatcherPriority.Render);
            }
            */
        }

        private void OnNewWave_Button_Click(object sender, RoutedEventArgs e)
        {
            var waveDialog = new WaveDialog(ProjectContext, new Wave(), Scene, UpdateOrCreate);
            SpartanSurvivorsToolViewModel.OpenWindowPanel(waveDialog.Guid, "New Wave", waveDialog, Window.GetWindow(this));
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            // Update or create
            var item = ProjectContext.Scenes.FirstOrDefault(x => x.StringId == Scene.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Scenes, Scene);
            else // Create
                ProjectContext.Scenes.Add(Scene);

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listView = (ListView)sender;
            var selectedItem = listView.SelectedItem;
            _selectedItem = selectedItem as Wave;
        }

        private void OnList_ListView_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var listView = (ListView)sender;

            HitTestResult r = VisualTreeHelper.HitTest(this, e.GetPosition(this));
            if (r.VisualHit.GetType() != typeof(ListBoxItem))
            {
                listView.UnselectAll();
                _selectedItem = null;
            }
        }

        private void OnDuplicate_Button_Click(object sender, RoutedEventArgs e)
        {
            // Copy selected
            var duplicatedEnemy = _selectedItem.Clone();
            duplicatedEnemy.StringId = System.Guid.NewGuid().ToString();
            duplicatedEnemy.Name += " Copy";

            // Create new
            Scene.Waves.Add(duplicatedEnemy);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var waveDialog = new WaveDialog(ProjectContext, _selectedItem.Clone(), Scene, UpdateOrCreate);
            SpartanSurvivorsToolViewModel.OpenWindowPanel(waveDialog.Guid, _selectedItem.Name + " - Wave", waveDialog, Window.GetWindow(this));
        }

        private void OnDelete_Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Are you sure?", "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (messageBoxResult == MessageBoxResult.Yes)
                Scene.Waves.Remove(_selectedItem);
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        private void OnBuildLevel_Button_Click(object sender, RoutedEventArgs e)
        {
            BuildOutput.Text = string.Empty;

            string mgcbPath = "../mgcb/mgcb.dll";
            string bathrobeCorePipeline = "../BathrobeCore.Pipeline/BathrobeCore.Content.Pipeline.dll";
            string mapPath = Path.Combine(@"../../Assets/Content/", Scene.Map);

            string args = $"{mgcbPath} /rebuild /reference:\"{bathrobeCorePipeline}\" /build:\"{mapPath}\" /incremental /intermediateDir:\"temp\" ";

            var proc = Process.Start(new ProcessStartInfo()
            {
                FileName = "dotnet",
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });
            proc.WaitForExit();

            string output = proc.StandardOutput.ReadToEnd();
            BuildOutput.Text = args + "\n" + output;
        }

        private void OnStartInTheGame_Button_Click(object sender, RoutedEventArgs e)
        {
            ProjectContext?.RunAction(Scene.StringId, null);
        }

        private void Prefabrain_Button_Click(object sender, RoutedEventArgs e)
        {
            Scene.WeatherMinSpawnDelay = 0.2f;
            Scene.WeatherMaxSpawnDelay = 0.4f;
            Scene.WeatherSpawnCount = 100;

            Scene.WeatherFallVelocity = 500;

            Scene.WeatherSizeX = 2;
            Scene.WeatherSizeY = 16;

            Scene.WeatherColorR = 240;
            Scene.WeatherColorG = 248;
            Scene.WeatherColorB = 255;
            Scene.WeatherColorA = 255;

            UpdateWeatherColorPicker();
        }

        private void Prefabsnow_Button_Click(object sender, RoutedEventArgs e)
        {
            Scene.WeatherMinSpawnDelay = 0.2f;
            Scene.WeatherMaxSpawnDelay = 0.4f;
            Scene.WeatherSpawnCount = 100;

            Scene.WeatherFallVelocity = 30;

            Scene.WeatherSizeX = 2;
            Scene.WeatherSizeY = 2;

            Scene.WeatherColorR = 255;
            Scene.WeatherColorG = 255;
            Scene.WeatherColorB = 255;
            Scene.WeatherColorA = 255;

            UpdateWeatherColorPicker();
        }

        private void onWeatherColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            Scene.WeatherColorR = (int)colorPicker.Color.RGB_R;
            Scene.WeatherColorG = (int)colorPicker.Color.RGB_G;
            Scene.WeatherColorB = (int)colorPicker.Color.RGB_B;
            Scene.WeatherColorA = (int)colorPicker.Color.A;
        }

        private void UpdateWeatherColorPicker()
        {
            byte r = (byte)(Scene.WeatherColorR ?? 255);
            byte g = (byte)(Scene.WeatherColorG ?? 255);
            byte b = (byte)(Scene.WeatherColorB ?? 255);
            byte a = (byte)(Scene.WeatherColorA ?? 255);

            // This will trigger the correct update pipeline in the plugin
            weatherColorPicker.SelectedColor = System.Windows.Media.Color.FromArgb(a, r, g, b);
        }
    }
}
