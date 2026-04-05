using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    public struct LayoutFile
    {
        public string Path { get; set; }
        public string Name { get; set; }
    }

    /// <summary>
    /// Interaction logic for LayoutManage.xaml
    /// </summary>
    public partial class LayoutManage : Window
    {
        public ObservableCollection<LayoutFile> Layouts { get; set; } = new ObservableCollection<LayoutFile>();

        public LayoutManage()
        {
            InitializeComponent();
            DataContext = this;

            LoadList();
        }

        private void LoadList()
        {
            if (Directory.Exists("layouts"))
            {
                Layouts.Clear();
                var layouts = new ObservableCollection<string>(Directory.GetFiles("layouts"));
                foreach (var file in layouts)
                {
                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file);
                    var item = new LayoutFile { Name = fileNameWithoutExtension, Path = file };
                    Layouts.Add(item);
                }
            }
        }

        // Actions
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is LayoutFile layoutFile)
            {
                if (File.Exists(layoutFile.Path))
                {
                    File.Delete(layoutFile.Path);
                    LoadList();
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is LayoutFile layoutFile)
            {
                var saveEditLayout = new LayoutEditSave(layoutFile);
                saveEditLayout.ShowDialog();
                LoadList();
            }
        }
    }
}
