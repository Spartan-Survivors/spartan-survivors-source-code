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
    public partial class PerksView : UserControl
    {
        private Perk _selectedItem;
        private ListCollectionView _filteredView;
        private ObservableCollection<Perk> _perksViewSource;


        public PerksView()
        {
            InitializeComponent();
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Initialize and copy reference
            _perksViewSource = new ObservableCollection<Perk>(project.Perks);
            _filteredView = new ListCollectionView(_perksViewSource);
            _filteredView.Filter = ItemFilter;

            // Subscribe to collection changes
            project.Perks.CollectionChanged += ProjectPerks_CollectionChanged;

            listViewItems.ItemsSource = project.Perks;
        }

        private void ProjectPerks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Rebuild the filtered collection from the latest project.Scenes list
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            _perksViewSource.Clear();
            foreach (var item in project.Perks)
            {
                _perksViewSource.Add(item);
            }

            _filteredView.Refresh(); // Refresh the filtered view
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = (sender as ListView)?.SelectedItem as Perk;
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
            var perks = project.Perks.Where(w => w.StringId != _selectedItem.StringId).ToList();

            var perkDialog = new PerkDialog(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(perkDialog.Guid, _selectedItem.Name + " - Perk", perkDialog);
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
            var perks = project.Perks.ToList();

            var perkDialog = new PerkDialog(project, new Perk());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(perkDialog.Guid, "New perk", perkDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Perk item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project.Perks.Where(x => x.StringId == item.StringId).Count() <= 0)
                project.Perks.Add(item);
        }

        public void RemoveItem(Perk item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var itemToRemove = project.Perks.Where(i => i.StringId == item.StringId).FirstOrDefault();
            if (itemToRemove != null)
            {
                project.DefaultPerks.Remove(itemToRemove);
                project.ShopPerks.Remove(itemToRemove);
                project.Perks.Remove(itemToRemove);
            }
        }

        // Filters
        private bool ItemFilter(object item)
        {
            if (item is Perk perk)
            {
                return string.IsNullOrEmpty(txtFilter.Text) ||
                       perk.Name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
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
                listViewItems.ItemsSource = project.Perks;
            }

            // Disable Drag & Drop when filtering
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDragSource(listViewItems, !isFiltering);
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDropTarget(listViewItems, !isFiltering);
        }
    }
}
