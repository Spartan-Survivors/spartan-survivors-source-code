using AvalonDock.Layout.Serialization;
using System.IO;
using System.Windows;

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for LayoutEditSave.xaml
    /// </summary>
    public partial class LayoutEditSave : Window
    {
        private string _path = string.Empty;

        public LayoutEditSave(LayoutFile? layoutFile = null)
        {
            InitializeComponent();

            if (layoutFile != null)
            {
                Title = "Edit";
                _path = layoutFile.Value.Path;
                TextBoxName.Text = layoutFile.Value.Name;
            }
            else
                Title = "Save";
        }

        private void Save()
        {
            if (SpartanSurvivorsToolView.DockingManager == null)
                return;

            string directoryPath = "layouts";
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            if (_path != string.Empty && File.Exists(_path))
                File.Delete(_path);
            else
                Properties.Settings.Default.CurrentLayout = directoryPath + "/" + TextBoxName.Text + ".xml";

            var serializer = new XmlLayoutSerializer(SpartanSurvivorsToolView.DockingManager);
            using (var writer = new StreamWriter(directoryPath + "/" + TextBoxName.Text + ".xml"))
            {
                serializer.Serialize(writer);
            }
        }

        // Actions
        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            Save();
            Close();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
