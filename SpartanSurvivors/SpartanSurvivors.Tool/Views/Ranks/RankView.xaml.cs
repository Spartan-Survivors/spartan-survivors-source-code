using SpartanSurvivors.Tool.Models;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace SpartanSurvivors.Tool.Views
{
    public partial class RankView : UserControl
    {
        private int _selectedIndex;
        private RankLevel _selectedItem;

        public RankView()
        {
            InitializeComponent();
            DataContextChanged += LoadedMethod;
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Subscribe to collection changes
            project.Rank.Levels.CollectionChanged += ProjectLevels_CollectionChanged;
        }

        private void ProjectLevels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RankListView.Items.Refresh();
        }

        private void LoadedMethod(object sender, DependencyPropertyChangedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project != null)
            {
                project.DocumentChanged += Project_DocumentChanged;
                project.InvokeDocumentChanged();
            }
        }

        private void Project_DocumentChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            project.Rank.Levels.CollectionChanged += (_, _) =>
            {
                ICollectionView cv = CollectionViewSource.GetDefaultView(RankListView.ItemsSource);
                if (RankListView.Items.CurrentItem != null)
                {
                    cv.Refresh();
                }
            };
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listView = (ListView)sender;
            var selectedItem = listView.SelectedItem;
            _selectedIndex = listView.SelectedIndex;
            _selectedItem = selectedItem as RankLevel;
        }

        private void OnList_ListView_MouseDown(object sender, MouseButtonEventArgs e)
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
            duplicatedEnemy.Name += " Copy";

            // Create new
            var project = DataContext as SpartanSurvivorsToolViewModel;
            project.Rank.Levels.Add(duplicatedEnemy);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var project = DataContext as SpartanSurvivorsToolViewModel;
            var weapons = project.Weapons.ToList();
            weapons.RemoveAll(weapon => project.DefaultWeapons.Contains(weapon));
            var perks = project.Perks.ToList();
            perks.RemoveAll(perk => project.DefaultPerks.Contains(perk));

            var dlg = new RankLevelDialog(_selectedItem.Clone(), weapons, perks, _selectedIndex);
            if (dlg.ShowDialog() == true)
            {
                project.Rank.Levels[dlg.Index] = dlg.RankLevel.Clone();
            }
        }

        private void OnDelete_Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Are you sure?", "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                var project = DataContext as SpartanSurvivorsToolViewModel;
                if (project.Rank.Levels.Count > 1)
                    project.Rank.Levels.Remove(_selectedItem);
                else
                    MessageBox.Show("The rank cannot be deleted, at least one rank is required.", "The rank cannot be deleted", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnNew_Button_Click(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            var weapons = project.Weapons.ToList();
            var perks = project.Perks.ToList();

            var dlg = new RankLevelDialog(new RankLevel(), weapons, perks, -1);
            if (dlg.ShowDialog() == true)
            {
                project.Rank.Levels.Add(dlg.RankLevel.Clone());
            }
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }
    }
}
