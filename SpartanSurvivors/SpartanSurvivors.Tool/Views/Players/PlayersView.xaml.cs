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
    /// <summary>
    /// Interaction logic for PlayersView.xaml
    /// </summary>
    public partial class PlayersView : UserControl
    {
        private Player _selectedItem;
        private ListCollectionView _filteredView;
        private ObservableCollection<Player> _playersViewSource;

        public PlayersView()
        {
            InitializeComponent();
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Initialize and copy reference
            _playersViewSource = new ObservableCollection<Player>(project.Players);
            _filteredView = new ListCollectionView(_playersViewSource);
            _filteredView.Filter = ItemFilter;

            // Subscribe to collection changes
            project.Players.CollectionChanged += ProjectPlayers_CollectionChanged;

            listViewItems.ItemsSource = project.Players;
        }

        private void ProjectPlayers_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Rebuild the filtered collection from the latest project.Scenes list
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            _playersViewSource.Clear();
            foreach (var item in project.Players)
            {
                _playersViewSource.Add(item);
            }

            _filteredView.Refresh(); // Refresh the filtered view
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = (sender as ListView)?.SelectedItem as Player;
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
            if (_selectedItem == null) return;

            var duplicated = _selectedItem.Clone();
            duplicated.StringId = Guid.NewGuid().ToString();
            duplicated.Name += " Copy";

            AddItem(duplicated);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var project = DataContext as SpartanSurvivorsToolViewModel;
            var weapons = project.Weapons.ToList();

            var playerDialog = new PlayerDialog(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(playerDialog.Guid, _selectedItem.Name + " - Character", playerDialog);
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
            var weapons = project.Weapons.ToList();

            var playerDialog = new PlayerDialog(project, new Player());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(playerDialog.Guid, "New character", playerDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Player item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project.Players.Where(x => x.StringId == item.StringId).Count() <= 0)
                project.Players.Add(item);
        }

        public void RemoveItem(Player item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var itemToRemove = project.Players.Where(i => i.StringId == item.StringId).FirstOrDefault();
            if (itemToRemove != null)
                project.Players.Remove(itemToRemove);
        }

        // Filters
        private bool ItemFilter(object item)
        {
            if (item is Player player)
            {
                return string.IsNullOrEmpty(txtFilter.Text) ||
                       player.Name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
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
                listViewItems.ItemsSource = project.Players;
            }

            // Disable Drag & Drop when filtering
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDragSource(listViewItems, !isFiltering);
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDropTarget(listViewItems, !isFiltering);
        }
    }
}
