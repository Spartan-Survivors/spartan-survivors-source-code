using AvalonDock;
using AvalonDock.Layout.Serialization;
using Catel.Linq;
using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    public partial class SpartanSurvivorsToolView : UserControl
    {
        public static DockingManager? DockingManager = null;

        public SpartanSurvivorsToolView()
        {
            InitializeComponent();
            LoadLayout(Properties.Settings.Default.CurrentLayout);

            DataContextChanged += SpartanSurvivorsToolView_DataContextChanged;
            DockingManager = dockManager;
        }

        private void SpartanSurvivorsToolView_DataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            DataContextChanged -= SpartanSurvivorsToolView_DataContextChanged;

            var viewModel = DataContext as MainWindowViewModel;
            if (viewModel != null)
            {
                var anchorables = layoutAnchorablePane.Children.ToList();
                viewModel.Tools = anchorables.ToList();
            }
        }

        private void LoadLayout(string path)
        {
            if (path.Length > 0 && File.Exists(path))
            {
                var serializer = new XmlLayoutSerializer(dockManager);
                using (var reader = new StreamReader(path))
                {
                    serializer.Deserialize(reader);
                }
            }
        }
    }
}
