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
    public partial class WeaponsView : UserControl
    {
        private Weapon _selectedItem;
        private ListCollectionView _filteredView;
        private ObservableCollection<Weapon> _weaponsViewSource;

        public WeaponsView()
        {
            InitializeComponent();
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Initialize and copy reference
            _weaponsViewSource = new ObservableCollection<Weapon>(project.Weapons);
            _filteredView = new ListCollectionView(_weaponsViewSource);
            _filteredView.Filter = ItemFilter;

            // Subscribe to collection changes
            project.Weapons.CollectionChanged += ProjectWeapons_CollectionChanged;

            listViewItems.ItemsSource = project.Weapons;
        }

        private void ProjectWeapons_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Rebuild the filtered collection from the latest project.Scenes list
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            _weaponsViewSource.Clear();
            foreach (var item in project.Weapons)
            {
                _weaponsViewSource.Add(item);
            }

            _filteredView.Refresh(); // Refresh the filtered view
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = (sender as ListView)?.SelectedItem as Weapon;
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
            var weapons = project.Weapons.Where(w => w.StringId != _selectedItem.StringId).ToList();

            var weaponDialog = new WeaponDialogNew(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(weaponDialog.Guid, _selectedItem.Name + " - Weapon", weaponDialog);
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

            var weaponDialog = new WeaponDialogNew(project, new Weapon());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(weaponDialog.Guid, "New weapon", weaponDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Weapon item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project.Weapons.Where(x => x.StringId == item.StringId).Count() <= 0)
                project.Weapons.Add(item);
        }

        public void RemoveItem(Weapon item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var itemToRemove = project.Weapons.Where(i => i.StringId == item.StringId).FirstOrDefault();
            if (itemToRemove != null)
            {
                project.Weapons.Remove(itemToRemove);
                project.DefaultWeapons.Remove(itemToRemove);
            }
        }

        // Filters
        private bool ItemFilter(object item)
        {
            if (item is Weapon weapon)
            {
                return string.IsNullOrEmpty(txtFilter.Text) ||
                       weapon.Name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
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
                listViewItems.ItemsSource = project.Weapons;
            }

            // Disable Drag & Drop when filtering
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDragSource(listViewItems, !isFiltering);
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDropTarget(listViewItems, !isFiltering);
        }
    }
}
