using SpartanSurvivors.Tool.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SpartanSurvivors.Tool.Views
{
    public partial class WaveDialog : UserControl, IAssetEditor
    {
        private readonly SpartanSurvivorsToolViewModel ProjectContext;

        public Wave Wave { get; private set; }

        private int _selectedIndex;
        private WaveEnemy _selectedItem;
        private Scene _scene;
        private Action _parentUpdateOrCreate;

        // IAssetEditor
        public string Guid { get => Wave.StringId; }

        public WaveDialog(SpartanSurvivorsToolViewModel project, Wave wave, Scene scene, Action parentUpdateOrCreate)
        {
            InitializeComponent();
            ProjectContext = project;
            Wave = wave;
            UpdateEnemiesName();
            _scene = scene;
            _parentUpdateOrCreate = parentUpdateOrCreate;
            DataContext = this;
        }

        private void OnNewEnemy_Button_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new WaveEnemyDialog(new WaveEnemy(), ProjectContext, OnSaveAndContinue);
            dlg.Owner = Window.GetWindow(this);
            if (dlg.ShowDialog() == true)
                Wave.Enemies.Add(dlg.WaveEnemy.Clone());
            UpdateEnemiesName();
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            // Update or create
            var item = _scene.Waves.ToList().FindIndex(x => x.StringId == Wave.StringId);
            if (item > -1) // Update
                _scene.Waves[item] = Wave;
            else // Create
                _scene.Waves.Add(Wave);

            IsEnabled = true;
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            _parentUpdateOrCreate?.Invoke();

            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            OnSaveAndContinue();
        }

        private void OnSaveAndContinue()
        {
            IsEnabled = false;
            UpdateOrCreate();
            _parentUpdateOrCreate?.Invoke();
            IsEnabled = true;
        }

        private void OnList_ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listView = (ListView)sender;
            var selectedItem = listView.SelectedItem;
            _selectedIndex = listView.SelectedIndex;
            _selectedItem = selectedItem as WaveEnemy;
        }

        private void OnEdit_Button_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_selectedItem == null)
                return;

            var dlg = new WaveEnemyDialog(_selectedItem.Clone(), ProjectContext, OnSaveAndContinue);
            dlg.Owner = Window.GetWindow(this);
            if (dlg.ShowDialog() == true)
                Wave.Enemies[_selectedIndex] = dlg.WaveEnemy.Clone();
            UpdateEnemiesName();
        }

        private void OnList_ListView_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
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

            // Create new
            Wave.Enemies.Add(duplicatedEnemy);
        }

        private void OnEdit_Button_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new WaveEnemyDialog(_selectedItem.Clone(), ProjectContext, OnSaveAndContinue);
            if (dlg.ShowDialog() == true)
                Wave.Enemies[_selectedIndex] = dlg.WaveEnemy.Clone();
            UpdateEnemiesName();
        }

        private void OnDelete_Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Are you sure?", "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (messageBoxResult == MessageBoxResult.Yes)
                Wave.Enemies.Remove(_selectedItem);
        }

        private void UpdateEnemiesName()
        {
            foreach (var enemy in Wave.Enemies)
            {
                var enemyData = ProjectContext.Enemies.Where(x => x.StringId == enemy.EnemyStringId).FirstOrDefault();
                if (enemyData != null)
                    enemy.Name = enemyData.Name;
                else
                    enemy.Name = "Undefined, please delete";
            }
        }

        private void ListView_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (((FrameworkElement)e.OriginalSource).DataContext is ListViewItem)
            {
                e.Handled = true;
            }
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }
    }
}
