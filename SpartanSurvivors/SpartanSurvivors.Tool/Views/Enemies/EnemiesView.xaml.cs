using SpartanSurvivors.Tool.Models;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace SpartanSurvivors.Tool.Views
{
    public partial class EnemiesView : UserControl
    {
        private Enemy _selectedItem;
        private ListCollectionView _filteredView;
        private ObservableCollection<Enemy> _enemiesViewSource;

        public EnemiesView()
        {
            InitializeComponent();
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Initialize and copy reference
            _enemiesViewSource = new ObservableCollection<Enemy>(project.Enemies);
            _filteredView = new ListCollectionView(_enemiesViewSource);
            _filteredView.Filter = ItemFilter;

            // Subscribe to collection changes
            project.Enemies.CollectionChanged += ProjectEnemies_CollectionChanged;

            listViewItems.ItemsSource = project.Enemies;
        }

        private void ProjectEnemies_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Rebuild the filtered collection from the latest project.Scenes list
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            _enemiesViewSource.Clear();
            foreach (var item in project.Enemies)
            {
                _enemiesViewSource.Add(item);
            }

            _filteredView.Refresh(); // Refresh the filtered view
        }


        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = (sender as ListView)?.SelectedItem as Enemy;
        }

        private void OnList_ListView_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(VisualTreeHelper.HitTest(this, e.GetPosition(this))?.VisualHit is ListBoxItem))
            {
                listViewItems.UnselectAll();
                _selectedItem = null;
            }
        }

        private void OnDuplicate_Button_Click(object sender, RoutedEventArgs e)
        {
            // Copy selected
            var duplicatedEnemy = _selectedItem.Clone();
            duplicatedEnemy.StringId = Guid.NewGuid().ToString();
            duplicatedEnemy.Name += " Copy";

            // Create new
            AddItem(duplicatedEnemy);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var project = DataContext as SpartanSurvivorsToolViewModel;
            var enemies = project.Enemies.ToList();

            var enemyDialog = new EnemyDialog(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(enemyDialog.Guid, _selectedItem.Name + " - Enemy", enemyDialog);
        }

        private void OnDelete_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem != null)
            {
                RemoveItem(_selectedItem);
            }
        }

        private void OnNew_Button_Click(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            var enemies = project.Enemies.ToList();

            var enemyDialog = new EnemyDialog(project, new Enemy());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(enemyDialog.Guid, "New enemy", enemyDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Enemy item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project.Enemies.Where(x => x.StringId == item.StringId).Count() <= 0)
                project.Enemies.Add(item);
        }

        public void RemoveItem(Enemy item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var itemToRemove = project.Enemies.Where(i => i.StringId == item.StringId).FirstOrDefault();
            if (itemToRemove != null)
                project.Enemies.Remove(itemToRemove);
        }

        // Filters
        private bool ItemFilter(object item)
        {
            if (item is Enemy enemy)
            {
                return string.IsNullOrEmpty(txtFilter.Text) ||
                       enemy.Name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        private void txtFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            bool isFiltering = !string.IsNullOrEmpty(txtFilter.Text);

            if (isFiltering)
            {
                // Filter applied -> Use the filtered view
                _filteredView.Refresh();
                listViewItems.ItemsSource = _filteredView;
            }
            else
            {
                // No filter -> Bind to the global collection
                listViewItems.ItemsSource = project.Enemies;
            }

            // Disable Drag & Drop when filtering
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDragSource(listViewItems, !isFiltering);
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDropTarget(listViewItems, !isFiltering);
        }
    }
}
