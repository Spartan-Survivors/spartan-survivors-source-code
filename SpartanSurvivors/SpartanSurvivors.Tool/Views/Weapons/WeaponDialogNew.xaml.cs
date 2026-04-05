using Catel.MVVM;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Tool.Controls;
using SpartanSurvivors.Tool.Models;
using SpartanSurvivors.Tool.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using static SpartanSurvivors.Tool.Controls.LabelCheckBox;
using static SpartanSurvivors.Tool.Controls.LabelHitboxInput;

namespace SpartanSurvivors.Tool.Views
{
    public partial class WeaponDialogNew : UserControl, INotifyPropertyChanged, IAssetEditor
    {
        public enum MonoViewports
        {
            PREVIEW = 0,
            SPRITE,
            EXPLOSION
        };

        private readonly SpartanSurvivorsToolViewModel ProjectContext;
        public Weapon Weapon { get; private set; }
        public List<Weapon> Weapons { get; private set; }
        public HitBox[] HitBoxes { get; private set; } = [];
        public HitBox[] ExplosionHitBoxes { get; private set; } = [];
        public int CurrentMonoViewports { get; set; } = (int)MonoViewports.PREVIEW;

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // IAssetEditor
        public string Guid { get => Weapon.StringId; }

        public WeaponDialogNew(SpartanSurvivorsToolViewModel project, Weapon weapon)
        {
            ProjectContext = project;

            Shared.ResourceManager.DEFAULT_EXPLOSION_TEXTURE = ProjectContext.Garbage.DefaultExplosionTexture;
            Shared.ResourceManager.DEFAULT_EXPLOSION_CRATER_TEXTURE = ProjectContext.Garbage.DefaultExplosionCraterTexture;

            Weapon = weapon;

            Weapons = ProjectContext.Weapons.Where(i => i.StringId != Weapon.StringId).ToList();
            ProjectContext.Weapons.CollectionChanged += Weapons_CollectionChanged;

            ReloadCommand = new Command(Reload);
            PauseCommand = new Command(Pause);

            // Add null choice
            var nullWeapon = new Weapon();
            nullWeapon.Name = "None";
            nullWeapon.StringId = "";
            Weapons.Insert(0, nullWeapon);

            InitializeComponent();
            DataContext = this;

            if (Properties.Settings.Default.WeaponSimulationColumnPreviewWidth > 0)
                LayoutGridColPreview.Width = new GridLength(Properties.Settings.Default.WeaponSimulationColumnPreviewWidth, GridUnitType.Pixel);

            if (Weapon.Sounds == null)
                Weapon.Sounds = new System.Collections.ObjectModel.ObservableCollection<string>();
            else
                GenerateSoundsUI();
        }

        private void Weapons_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Weapons = ProjectContext.Weapons.Where(i => i.StringId != Weapon.StringId).ToList();

            // Add null choice
            var nullWeapon = new Weapon();
            nullWeapon.Name = "None";
            nullWeapon.StringId = "";
            Weapons.Insert(0, nullWeapon);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Weapons)));
        }

        public void Dispose()
        {
            ProjectContext.Weapons.CollectionChanged -= Weapons_CollectionChanged;
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            // Update or create
            Weapon.UpdateData();

            var item = ProjectContext.Weapons.FirstOrDefault(x => x.StringId == Weapon.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Weapons, Weapon);
            else // Create
                ProjectContext.Weapons.Add(Weapon);

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnSaveAndContinue_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            RefreshPreview();
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrCreate();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnProjectileTrajectory_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = (ComboBox)sender;
            var selectedValue = (int)comboBox.SelectedValue;

            if (selectedValue == 1) // Curve
            {
                if (Weapon.ProjectileBehaviorType < 3)
                    Weapon.ProjectileBehaviorType = 3;
            }
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnProjectionType_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = (ComboBox)sender;
            var selectedValue = (int)comboBox.SelectedValue;

            if (selectedValue == 1) // Burst
            {
                BurstGroup.Visibility = Visibility.Visible;
            }
            else
            {
                BurstGroup.Visibility = Visibility.Collapsed;
            }
        }

        private void OnAddSound_Click_Button(object sender, RoutedEventArgs e)
        {
            Weapon.Sounds.Add("");
            GenerateSoundsUI();

            // Open the select window of latest the input
            var newInputGrid = SoundsInputList.Children.OfType<Grid>().LastOrDefault();
            if (newInputGrid != null)
            {
                var newInput = newInputGrid.Children.OfType<LabelFileSelector>().FirstOrDefault();
                newInput?.OpenFileDialog();
            }
        }

        private void GenerateSoundsUI()
        {
            SoundsInputList.Children.Clear();

            if (Weapon.Sounds.Count == 0)
                return;

            for (var i = 0; i < Weapon.Sounds.Count; i++)
            {
                if (Weapon.Sounds[i] == null)
                    Weapon.Sounds[i] = "";

                var tempGrid = new Grid();
                tempGrid.Margin = new System.Windows.Thickness(0, 0, 0, 12);
                tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tempGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });

                var tempFileSelector = new LabelAudioSelector();
                tempFileSelector.Label = "Audio file";
                tempFileSelector.Text = Weapon.Sounds[i];
                tempFileSelector.SetValue(Grid.ColumnProperty, 0);
                tempFileSelector.Tag = i;
                tempFileSelector.TextChanged += (object sender, TextChangedEventArgs e) =>
                {
                    var s = (LabelAudioSelector)sender;
                    Weapon.Sounds[(int)s.Tag] = s.Text;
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
                    Weapon.Sounds.RemoveAt(index);
                    GenerateSoundsUI();
                };

                tempGrid.Children.Add(tempFileSelector);
                tempGrid.Children.Add(deleteSound);

                SoundsInputList.Children.Add(tempGrid);
            }
        }

        private void onHitBox_TextBox_TextChanged(object sender, FloatValueChangedEventArgs e)
        {
            HitBoxes = [new HitBox { Width = e.X, Height = e.Y, Color = Color.Yellow }];
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HitBoxes)));
        }

        private void onHitBoxExplosion_TextBox_TextChanged(object sender, FloatValueChangedEventArgs e)
        {
            ExplosionHitBoxes = [new HitBox { Width = e.X, Height = e.Y, Color = Color.Yellow }];
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ExplosionHitBoxes)));
        }

        private void OnMonoPreview_Button_Click(object sender, RoutedEventArgs e)
        {
            CurrentMonoViewports = (int)MonoViewports.PREVIEW;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentMonoViewports)));
        }

        private void OnMonoSprite_Button_Click(object sender, RoutedEventArgs e)
        {
            CurrentMonoViewports = (int)MonoViewports.SPRITE;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentMonoViewports)));
        }

        private void OnMonoExplosion_Button_Click(object sender, RoutedEventArgs e)
        {
            CurrentMonoViewports = (int)MonoViewports.EXPLOSION;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentMonoViewports)));
        }

        public void OnExplosion_CheckBox_Checked(object sender, BoolValueChangedEventArgs e)
        {
            if (e.IsChecked == false && CurrentMonoViewports == (int)MonoViewports.EXPLOSION)
            {
                CurrentMonoViewports = (int)MonoViewports.PREVIEW;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentMonoViewports)));
            }
        }

        private void RefreshPreview()
        {
            Weapon.UpdateData();
            WeaponSimulationMono.UpdateWeapon();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Weapon)));
        }

        private void Refresh_Button_Click(object sender, RoutedEventArgs e)
        {
            RefreshPreview();
        }

        private void GridSplitter_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            Properties.Settings.Default.WeaponSimulationColumnPreviewWidth = LayoutGridColPreview.Width.Value;
        }

        // Commands
        public ICommand ReloadCommand { get; }
        public void Reload()
        {
            RefreshPreview();
        }

        public ICommand PauseCommand { get; }
        public void Pause()
        {
            WeaponSimulationMono.PauseResumeAction();
        }
    }
}
