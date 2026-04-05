using SpartanSurvivors.Tool.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for DifficultiesView.xaml
    /// </summary>
    public partial class DifficultiesView : UserControl
    {
        private Difficulty _selectedItem;

        public DifficultiesView()
        {
            InitializeComponent();
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listView = (ListView)sender;
            var selectedItem = listView.SelectedItem;
            _selectedItem = selectedItem as Difficulty;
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
            var duplicatedDifficulty = _selectedItem.Clone();
            duplicatedDifficulty.StringId = Guid.NewGuid().ToString();
            duplicatedDifficulty.Name += " Copy";

            // Create new
            AddItem(duplicatedDifficulty);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var project = DataContext as SpartanSurvivorsToolViewModel;

            var difficultyDialog = new DifficultyDialog(project, _selectedItem.Clone());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(difficultyDialog.Guid, _selectedItem.Name + " - Difficulty", difficultyDialog);
        }

        private void OnDelete_Button_Click(object sender, RoutedEventArgs e)
        {
            // Copy
            var copyItem = _selectedItem.Clone();

            // Remove
            RemoveItem(_selectedItem);
        }

        private void OnNew_Button_Click(object sender, RoutedEventArgs e)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var difficultyDialog = new DifficultyDialog(project, new Difficulty());
            SpartanSurvivorsToolViewModel.OpenWindowPanel(difficultyDialog.Guid, "New difficulty", difficultyDialog);
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        // Methods
        public void AddItem(Difficulty item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;
            if (project.Difficulties.Where(x => x.StringId == item.StringId).Count() <= 0)
                project.Difficulties.Add(item);
        }

        public void RemoveItem(Difficulty item)
        {
            var project = DataContext as SpartanSurvivorsToolViewModel;

            var itemToRemove = project.Difficulties.Where(i => i.StringId == item.StringId).FirstOrDefault();
            if (itemToRemove != null)
                project.Difficulties.Remove(itemToRemove);
        }

    }
}
