using SpartanSurvivors.Tool.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SpartanSurvivors.Tool.Views
{
    public partial class WaveEnemyDialog : Window
    {
        public SpartanSurvivorsToolViewModel ProjectContext { get; private set; }

        public WaveEnemy WaveEnemy { get; private set; }
        public List<Enemy> Enemies { get; private set; }

        private Action _parentUpdateOrCreate;

        public WaveEnemyDialog(WaveEnemy waveEnemy, SpartanSurvivorsToolViewModel project, Action parentUpdateOrCreate)
        {
            InitializeComponent();
            WaveEnemy = waveEnemy;
            ProjectContext = project;
            DataContext = this;
            _parentUpdateOrCreate = parentUpdateOrCreate;
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            IsEnabled = false;
            DialogResult = true;
            _parentUpdateOrCreate?.Invoke();
            Close();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // UI
        private void EnemiesComboBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                comboBox.IsDropDownOpen = true;
            }
        }

        private void EnemiesComboBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox != null && !comboBox.IsDropDownOpen)
            {
                comboBox.IsDropDownOpen = true;
                e.Handled = true; // Prevents the click from closing the dropdown immediately
            }
        }

        private void EnemiesComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            var comboBox = sender as ComboBox;
            if (comboBox == null) return;

            // Check if the user pressed Enter
            if (e.Key == Key.Enter || e.Key == Key.Tab)
            {
                if (comboBox.Items.Count > 0)
                {
                    // Select the first filtered item if available
                    comboBox.SelectedItem = comboBox.Items[0];

                    // Commit the selection
                    comboBox.IsDropDownOpen = false;

                    // Move focus away to confirm selection (optional)
                    Keyboard.ClearFocus();
                }

                // Prevent default Enter behavior
                if (e.Key == Key.Enter)
                    e.Handled = true;
            }
        }
    }
}
