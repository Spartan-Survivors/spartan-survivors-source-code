using ColorPicker;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Tool.Models;
using SpartanSurvivors.Tool.Utilities;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SpartanSurvivors.Tool.Views
{
    /// <summary>
    /// Interaction logic for PlayerDialog.xaml
    /// </summary>
    public partial class PlayerDialog : UserControl, INotifyPropertyChanged, IAssetEditor
    {
        private readonly SpartanSurvivorsToolViewModel ProjectContext;

        public Player Player { get; private set; }

        public List<Weapon> Weapons { get; private set; }
        public List<Weapon> FirstLevelWeapons { get; private set; }

        public List<Perk> Perks { get; private set; }
        public List<Perk> FirstLevelPerks { get; private set; }

        public HitBox[] HitBoxes { get; private set; } = [];

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        // IAssetEditor
        public string Guid { get => Player.StringId; }

        public PlayerDialog(SpartanSurvivorsToolViewModel project, Player player)
        {
            ProjectContext = project;

            Weapons = ProjectContext.Weapons.ToList();
            FirstLevelWeapons = ProjectContext.Weapons.Where(x => x.FirstLevel == true).ToList();

            Perks = ProjectContext.Perks.ToList();
            FirstLevelPerks = ProjectContext?.Perks.Where(x => x.FirstLevel == true).ToList();

            ProjectContext.Weapons.CollectionChanged += Weapons_CollectionChanged;
            ProjectContext.Perks.CollectionChanged += Perks_CollectionChanged;

            // Add null choice
            var nullWeapon = new Weapon();
            nullWeapon.Name = "None";
            nullWeapon.StringId = "";
            Weapons.Insert(0, nullWeapon);

            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            InitializeComponent();

            Player = player;
            DataContext = this;

            MonoGameContent.DataContext = this;

            // Player
            {
                var r = Player.TakeDamageColorShieldR;
                var g = Player.TakeDamageColorShieldG;
                var b = Player.TakeDamageColorShieldB;

                PlayerDamageTintColorShield.Color.A = 255;
                PlayerDamageTintColorShield.Color.RGB_R = r;
                PlayerDamageTintColorShield.Color.RGB_G = g;
                PlayerDamageTintColorShield.Color.RGB_B = b;
            }

            {
                var r = Player.TakeDamageColorR;
                var g = Player.TakeDamageColorG;
                var b = Player.TakeDamageColorB;

                PlayerDamageTintColor.Color.A = 255;
                PlayerDamageTintColor.Color.RGB_R = r;
                PlayerDamageTintColor.Color.RGB_G = g;
                PlayerDamageTintColor.Color.RGB_B = b;
            }

            // Hitboxes
            HitBoxes = [
                new HitBox { Width = Player.HitboxX, Height = Player.HitboxY, Color = Color.Red },
                new HitBox { Width = Player.HitboxSensorX, Height = Player.HitboxSensorY, Color = Color.Yellow }
            ];
        }

        private void Weapons_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Weapons = ProjectContext.Weapons.ToList();
            FirstLevelWeapons = ProjectContext.Weapons.Where(x => x.FirstLevel == true).ToList();

            // Add null choice
            var nullWeapon = new Weapon();
            nullWeapon.Name = "None";
            nullWeapon.StringId = "";
            Weapons.Insert(0, nullWeapon);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Weapons)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FirstLevelWeapons)));
        }

        private void Perks_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Perks = ProjectContext.Perks.ToList();
            FirstLevelPerks = ProjectContext.Perks.Where(x => x.FirstLevel == true).ToList();

            // Add null choice
            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Perks)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FirstLevelPerks)));
        }

        public void Dispose()
        {
            ProjectContext.Weapons.CollectionChanged -= Weapons_CollectionChanged;
            ProjectContext.Perks.CollectionChanged -= Perks_CollectionChanged;
        }

        private void UpdateOrCreate()
        {
            IsEnabled = false;

            var item = ProjectContext.Players.FirstOrDefault(x => x.StringId == Player.StringId);
            if (item != null) // Update
                ProjectContext.UpdateItem(ProjectContext.Players, Player);
            else // Create
                ProjectContext.Players.Add(Player);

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

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnPlayerDamageTintColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            Player.TakeDamageColorR = (int)colorPicker.Color.RGB_R;
            Player.TakeDamageColorG = (int)colorPicker.Color.RGB_G;
            Player.TakeDamageColorB = (int)colorPicker.Color.RGB_B;
        }

        private void OnPlayerDamageTintColorShield_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;

            Player.TakeDamageColorShieldR = (int)colorPicker.Color.RGB_R;
            Player.TakeDamageColorShieldG = (int)colorPicker.Color.RGB_G;
            Player.TakeDamageColorShieldB = (int)colorPicker.Color.RGB_B;
        }

        private void onHitBox_TextBox_TextChanged(object sender, Controls.LabelHitboxInput.FloatValueChangedEventArgs e)
        {
            HitBoxes[0].Width = e.X;
            HitBoxes[0].Height = e.Y;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HitBoxes)));
        }

        private void onHitBoxSensor_TextBox_TextChanged(object sender, Controls.LabelHitboxInput.FloatValueChangedEventArgs e)
        {
            HitBoxes[1].Width = e.X;
            HitBoxes[1].Height = e.Y;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HitBoxes)));
        }
    }
}
