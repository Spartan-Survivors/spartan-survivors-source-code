using ColorPicker;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Tool.Controls;
using SpartanSurvivors.Tool.Models;
using SpartanSurvivors.Tool.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for EnemyDialog.xaml
    /// </summary>
    public partial class EnemyDialog : UserControl, INotifyPropertyChanged, IDisposable, IAssetEditor
    {
        public SpartanSurvivorsToolViewModel ProjectContext { get; private set; }
        public Enemy Enemy { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public List<Weapon> Weapons { get; private set; }
        public HitBox[] HitBoxes { get; private set; } = [];

        private Weapon _selectedWeaponItem;

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // IAssetEditor
        public string Guid { get => Enemy.StringId; }

        public EnemyDialog(SpartanSurvivorsToolViewModel project, Enemy enemy)
        {
            ProjectContext = project;

            Enemies = ProjectContext.Enemies.ToList();
            // Add null choice
            var nullEnemy = new Enemy();
            nullEnemy.Name = "None";
            nullEnemy.StringId = "";
            Enemies.Insert(0, nullEnemy);
            ProjectContext.Enemies.CollectionChanged += Enemies_CollectionChanged;

            InitializeComponent();

            Enemy = enemy;
            DataContext = this;

            Weapons = ProjectContext.Weapons.ToList();
            ProjectContext.Weapons.CollectionChanged += Weapons_CollectionChanged;

            Enemy.EquippedWeapons = new ObservableCollection<Weapon>(ProjectContext.Weapons.Where(x => Enemy.EquippedWeaponsIds.Contains(x.StringId)));

            // In vars because when Color is changed,onBloodColor_ColorPicker_ColorChanged
            // is called and override green and blue.
            var r = Enemy.BloodColorR;
            var g = Enemy.BloodColorG;
            var b = Enemy.BloodColorB;

            BloodColorPicker.Color.A = 255;
            BloodColorPicker.Color.RGB_R = r;
            BloodColorPicker.Color.RGB_G = g;
            BloodColorPicker.Color.RGB_B = b;

            MonoGameContent.DataContext = this;

            if (Enemy.Sprites == null)
                Enemy.Sprites = new ObservableCollection<string>();
            else
                GenerateSpritesUI();
        }

        private void Enemies_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Enemies = ProjectContext.Enemies.ToList();

            // Add null choice
            var nullEnemy = new Enemy();
            nullEnemy.Name = "None";
            nullEnemy.StringId = "";
            Enemies.Insert(0, nullEnemy);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Enemies)));
        }

        private void Weapons_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Weapons = ProjectContext.Weapons.ToList();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Weapons)));
        }

        public void Dispose()
        {
            ProjectContext.Weapons.CollectionChanged -= Weapons_CollectionChanged;
            ProjectContext.Enemies.CollectionChanged -= Enemies_CollectionChanged;
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            // Update or create
            Enemy.UpdateData();

            var item = ProjectContext.Enemies.FirstOrDefault(x => x.StringId == Enemy.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Enemies, Enemy);
            else // Create
                ProjectContext.Enemies.Add(Enemy);

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void onBloodColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            Enemy.BloodColorR = (int)colorPicker.Color.RGB_R;
            Enemy.BloodColorG = (int)colorPicker.Color.RGB_G;
            Enemy.BloodColorB = (int)colorPicker.Color.RGB_B;
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnAddSprite_Click_Button(object sender, RoutedEventArgs e)
        {
            Enemy.Sprites.Add("");
            GenerateSpritesUI();

            // Open the select window of latest the input
            var newInputGrid = SpritesInputList.Children.OfType<Grid>().LastOrDefault();
            if (newInputGrid != null)
            {
                var newInput = newInputGrid.Children.OfType<LabelSpriteFactorySelector>().FirstOrDefault();
                newInput?.OpenFileDialog();
            }
        }

        private void GenerateSpritesUI()
        {
            SpritesInputList.Children.Clear();

            if (Enemy.Sprites.Count == 0)
                return;

            for (var i = 0; i < Enemy.Sprites.Count; i++)
            {
                if (Enemy.Sprites[i] == null)
                    Enemy.Sprites[i] = "";

                var tempGrid = new Grid();
                tempGrid.Margin = new System.Windows.Thickness(0, 0, 0, 12);
                tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });

                var tempFileSelector = new LabelSpriteFactorySelector();
                tempFileSelector.Label = "SF file";
                tempFileSelector.Text = Enemy.Sprites[i];
                tempFileSelector.SetValue(Grid.ColumnProperty, 0);
                tempFileSelector.Tag = i;
                tempFileSelector.TextChanged += (object sender, TextChangedEventArgs e) =>
                {
                    var s = (LabelSpriteFactorySelector)sender;
                    Enemy.Sprites[(int)s.Tag] = s.Text;
                };

                var deleteSound = new Button();
                deleteSound.Width = 20;
                deleteSound.Height = 20;

                var closeIconImg = new Image();
                closeIconImg.Source = new BitmapImage(new Uri("/Resources/Icons/Close/Close_red_16x.png", UriKind.Relative));
                closeIconImg.Width = 12;
                closeIconImg.Height = 12;

                deleteSound.Content = closeIconImg;
                deleteSound.ToolTip = "Delete the sound";
                deleteSound.SetValue(Grid.ColumnProperty, 1);
                deleteSound.Tag = i;
                deleteSound.Click += (object sender, RoutedEventArgs e) =>
                {
                    var index = (int)((Button)sender).Tag;
                    Enemy.Sprites.RemoveAt(index);
                    GenerateSpritesUI();
                };

                tempGrid.Children.Add(tempFileSelector);
                tempGrid.Children.Add(deleteSound);

                SpritesInputList.Children.Add(tempGrid);
            }
        }

        // Weapons
        private void OnList_DefaultWeapons_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listBox = (ListBox)sender;
            var selectedItem = listBox.SelectedItem;
            _selectedWeaponItem = selectedItem as Weapon;
        }

        private void Remove_DefaultWeapons_Click(object sender, RoutedEventArgs e)
        {
            Enemy.EquippedWeapons.Remove(_selectedWeaponItem);
        }

        private void onHitBox_TextBox_TextChanged(object sender, LabelHitboxInput.FloatValueChangedEventArgs e)
        {
            HitBoxes = [new HitBox { Width = e.X, Height = e.Y, Color = Color.Red }];
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HitBoxes)));
        }
    }
}
