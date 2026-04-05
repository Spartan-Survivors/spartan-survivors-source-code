using SpartanSurvivors.Tool.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Specialized;

namespace SpartanSurvivors.Tool.Views
{
    public partial class ScenesView : UserControl
    {
        private Scene _selectedItem;
        private ListCollectionView _filteredView;
        private ObservableCollection<Scene> _scenesViewSource;

        public ScenesView()
        {
            InitializeComponent();
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            // Initialize and copy reference
            _scenesViewSource = new ObservableCollection<Scene>(project.Scenes);
            _filteredView = new ListCollectionView(_scenesViewSource);
            _filteredView.Filter = ItemFilter;

            // Subscribe to collection changes
            project.Scenes.CollectionChanged += ProjectScenes_CollectionChanged;

            listViewItems.ItemsSource = project.Scenes;
        }

        private void ProjectScenes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // Rebuild the filtered collection from the latest project.Scenes list
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project == null) return;

            _scenesViewSource.Clear();
            foreach (var scene in project.Scenes)
            {
                _scenesViewSource.Add(scene);
            }

            _filteredView.Refresh(); // Refresh the filtered view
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
                listViewItems.ItemsSource = project.Scenes;
            }

            // Disable Drag & Drop when filtering
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDragSource(listViewItems, !isFiltering);
            GongSolutions.Wpf.DragDrop.DragDrop.SetIsDropTarget(listViewItems, !isFiltering);
        }

        private bool ItemFilter(object item)
        {
            if (item is Scene scene)
            {
                return string.IsNullOrEmpty(txtFilter.Text) ||
                       scene.Name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = (sender as ListView)?.SelectedItem as Scene;
        }

        private void OnList_ListView_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(VisualTreeHelper.HitTest(this, e.GetPosition(this))?.VisualHit is ListBoxItem))
            {
                listViewItems.UnselectAll();
                _selectedItem = null;
            }
        }

        private void OnStartInTheGame_MenuItem_Click(object sender, RoutedEventArgs e)
        {
            (DataContext as SpartanSurvivorsToolViewModel)?.RunAction(_selectedItem?.StringId, null);
        }

        private void OnStartInTheGame_Button_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is Scene tempScene)
            {
                (DataContext as SpartanSurvivorsToolViewModel)?.RunAction(tempScene.StringId, null);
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
            if (_selectedItem == null) return;

            var project = DataContext as SpartanSurvivorsToolViewModel;
            var sceneDialog = new SceneDialog(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(sceneDialog.Guid, $"{_selectedItem.Name} - Scene", sceneDialog);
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
            var sceneDialog = new SceneDialog(project, new Scene());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(sceneDialog.Guid, "New scene", sceneDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Scene item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project != null && !project.Scenes.Any(x => x.StringId == item.StringId))
            {
                project.Scenes.Add(item); // This will trigger the CollectionChanged event
            }
        }

        public void RemoveItem(Scene item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            var itemToRemove = project?.Scenes.FirstOrDefault(i => i.StringId == item.StringId);
            if (itemToRemove != null)
            {
                project.Scenes.Remove(itemToRemove); // This will trigger the CollectionChanged event
            }
        }
    }
}
