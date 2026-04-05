using SpartanSurvivors.Tool.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace SpartanSurvivors.Tool.Views
{
    public partial class RankLevelDialog : Window
    {
        public RankLevel RankLevel { get; private set; }
        public List<Weapon> Weapons { get; private set; }
        public List<Perk> Perks { get; private set; }
        public int Index { get; private set; }

        public RankLevelDialog(RankLevel rankLevel, List<Weapon> weapons, List<Perk> perks, int index)
        {
            RankLevel = rankLevel;
            Weapons = weapons.Where(x => x.FirstLevel).ToList();
            Perks = perks.Where(x => x.FirstLevel).ToList();

            // Add null choices
            var nullWeapon = new Weapon();
            nullWeapon.Name = "None";
            nullWeapon.StringId = "";
            Weapons.Insert(0, nullWeapon);

            var nullPerk = new Perk();
            nullPerk.Name = "None";
            nullPerk.StringId = "";
            Perks.Insert(0, nullPerk);

            InitializeComponent();
            DataContext = this;
            Index = index;
            Title = RankLevel.Name != null ? RankLevel.Name : "New" + " - Rank";
        }

        private void OnOk_Button_Click(object sender, RoutedEventArgs e)
        {
            IsEnabled = false;

            DialogResult = true;
            Close();
        }

        private void IsCancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
