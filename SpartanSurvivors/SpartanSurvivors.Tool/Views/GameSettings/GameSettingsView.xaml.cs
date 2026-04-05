using Catel.Reflection;
using ColorPicker;
using SpartanSurvivors.Tool.Controls;
using SpartanSurvivors.Tool.Models;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpartanSurvivors.Tool.Views
{
    public class GameSettingsViewWeapon : CustomViewModel
    {
        public Weapon Weapon { get; set; }

        private bool _isSelected = true;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                SetPropertyValue(ref _isSelected, value, nameof(IsSelected));
            }
        }

        public GameSettingsViewWeapon(Weapon weapon, bool isSelected)
        {
            Weapon = weapon;
            IsSelected = isSelected;
        }
    }

    public class GameSettingsViewPerk : CustomViewModel
    {
        public Perk Perk { get; set; }

        private bool _isSelected = true;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                SetPropertyValue(ref _isSelected, value, nameof(IsSelected));
            }
        }

        public GameSettingsViewPerk(Perk perk, bool isSelected)
        {
            Perk = perk;
            IsSelected = isSelected;
        }
    }

    /// <summary>
    /// Interaction logic for GameSettingsView.xaml
    /// </summary>
    public partial class GameSettingsView : UserControl, IAssetEditor
    {
        public SpartanSurvivorsToolViewModel ProjectContext { get; private set; }

        public ObservableCollection<GameSettingsViewWeapon> WeaponsManagement { get; private set; }
        public ObservableCollection<GameSettingsViewPerk> PerksManagement { get; private set; }
        public ObservableCollection<GameSettingsViewPerk> UpgradesManagement { get; private set; }

        // IAssetEditor
        public string Guid { get => "game_settings"; }

        public GameSettingsView(SpartanSurvivorsToolViewModel project)
        {
            InitializeComponent();
            ProjectContext = project;
            DataContext = this;

            WeaponsManagement = new ObservableCollection<GameSettingsViewWeapon>();
            PerksManagement = new ObservableCollection<GameSettingsViewPerk>();
            UpgradesManagement = new ObservableCollection<GameSettingsViewPerk>();

            ProjectContext.WeaponsFilteredFirstLevel.ForEach((e) =>
            {
                // Check only the stringId in DefaultWeapons collection
                bool isContained = ProjectContext.DefaultWeapons.Any(weapon => weapon.StringId == e.StringId);
                WeaponsManagement.Add(new GameSettingsViewWeapon(e, isContained));
            });

            ProjectContext.PerksFilteredFirstLevel.ForEach((e) =>
            {
                // Check only the stringId in DefaultPerks collection
                bool isContained = ProjectContext.DefaultPerks.Any(perk => perk.StringId == e.StringId);
                PerksManagement.Add(new GameSettingsViewPerk(e, isContained));
            });

            ProjectContext.PerksFilteredUpgrade.ForEach((e) =>
            {
                // Check only the stringId in ShopPerks collection
                bool isContained = ProjectContext.ShopPerks.Any(perk => perk.StringId == e.StringId);
                UpgradesManagement.Add(new GameSettingsViewPerk(e, isContained));
            });

            ProjectContext.Weapons.CollectionChanged += Weapons_CollectionChanged;
            ProjectContext.Perks.CollectionChanged += Perks_CollectionChanged;

            Project_DocumentChanged();
            GenerateXPRangeUI();
        }

        private void Project_DocumentChanged()
        {
            var project = ProjectContext;

            // Enemies
            {
                var r = project.TakeDamage.TakeDamageColorR;
                var g = project.TakeDamage.TakeDamageColorG;
                var b = project.TakeDamage.TakeDamageColorB;

                DamageTintColor.Color.A = 255;
                DamageTintColor.Color.RGB_R = r;
                DamageTintColor.Color.RGB_G = g;
                DamageTintColor.Color.RGB_B = b;
            }

            // Score
            {
                var r = project.Garbage.ScoreColorR;
                var g = project.Garbage.ScoreColorG;
                var b = project.Garbage.ScoreColorB;

                ScoreColor.Color.A = 255;
                ScoreColor.Color.RGB_R = r;
                ScoreColor.Color.RGB_G = g;
                ScoreColor.Color.RGB_B = b;
            }

            // Drop Damage Boost
            {
                var r = project.Garbage.DropDamageColorR;
                var g = project.Garbage.DropDamageColorG;
                var b = project.Garbage.DropDamageColorB;
                var a = project.Garbage.DropDamageColorA;

                DropDamageColor.Color.A = a;
                DropDamageColor.Color.RGB_R = r;
                DropDamageColor.Color.RGB_G = g;
                DropDamageColor.Color.RGB_B = b;
            }

            // Drop Speed Boost
            {
                var r = project.Garbage.DropSpeedColorR;
                var g = project.Garbage.DropSpeedColorG;
                var b = project.Garbage.DropSpeedColorB;
                var a = project.Garbage.DropSpeedColorA;

                DropSpeedColor.Color.A = a;
                DropSpeedColor.Color.RGB_R = r;
                DropSpeedColor.Color.RGB_G = g;
                DropSpeedColor.Color.RGB_B = b;
            }

            // Drop Overshield
            {
                var r = project.Garbage.DropOvershieldColorR;
                var g = project.Garbage.DropOvershieldColorG;
                var b = project.Garbage.DropOvershieldColorB;

                DropOvershieldColor.Color.A = 255;
                DropOvershieldColor.Color.RGB_R = r;
                DropOvershieldColor.Color.RGB_G = g;
                DropOvershieldColor.Color.RGB_B = b;
            }

            project.SaveWeakCommand.Execute(null);
        }

        private void Weapons_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                // Handle additions
                foreach (var newItem in e.NewItems)
                {
                    var item = newItem as Weapon;
                    if (item != null && item.FirstLevel)
                        WeaponsManagement.Add(new GameSettingsViewWeapon(item, false));
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                // Handle removals
                foreach (var oldItem in e.OldItems)
                {
                    var toRemove = WeaponsManagement.FirstOrDefault(x => x.Weapon == oldItem as Weapon);
                    WeaponsManagement.Remove(toRemove);
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Replace)
            {
                // Handle replaces
                foreach (var newItem in e.NewItems)
                {
                    var newWeapon = newItem as Weapon;
                    if (newWeapon != null)
                    {
                        var toModify = WeaponsManagement.FirstOrDefault(x => x.Weapon.StringId == newWeapon.StringId);
                        if (newWeapon.FirstLevel == false)
                            WeaponsManagement.Remove(toModify);
                        else if (toModify.Weapon != null)
                        {
                            toModify.Weapon.Name = newWeapon.Name;
                            toModify.Weapon.FirstLevel = newWeapon.FirstLevel;
                            toModify.Weapon = newWeapon;
                        }
                        else
                            WeaponsManagement.Add(new GameSettingsViewWeapon(newWeapon, false));
                    }
                }
            }
        }

        private void Perks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                // Handle additions
                foreach (var newItem in e.NewItems)
                {
                    var item = newItem as Perk;
                    if (item != null)
                    {
                        if (item.FirstLevel && !item.Upgrade)
                            PerksManagement.Add(new GameSettingsViewPerk(item, false));
                        if (item.FirstLevel && item.Upgrade)
                            UpgradesManagement.Add(new GameSettingsViewPerk(item, false));
                    }
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                // Handle removals
                foreach (var oldItem in e.OldItems)
                {
                    {
                        // Perks
                        var toRemove = PerksManagement.FirstOrDefault(x => x.Perk == oldItem as Perk);
                        PerksManagement.Remove(toRemove);
                    }

                    {
                        // Upgrades
                        var toRemove = UpgradesManagement.FirstOrDefault(x => x.Perk == oldItem as Perk);
                        UpgradesManagement.Remove(toRemove);
                    }
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Replace)
            {
                // Handle replaces
                foreach (var newItem in e.NewItems)
                {
                    var newPerk = newItem as Perk;
                    if (newPerk != null)
                    {
                        // Perks
                        {
                            var toModify = PerksManagement.FirstOrDefault(x => x.Perk.StringId == newPerk.StringId);
                            if (newPerk.FirstLevel == false || newPerk.Upgrade == true)
                                PerksManagement.Remove(toModify);
                            else if (toModify != null && toModify.Perk != null)
                            {
                                toModify.Perk.Name = newPerk.Name;
                                toModify.Perk.FirstLevel = newPerk.FirstLevel;
                                toModify.Perk = newPerk;
                            }
                            else
                                PerksManagement.Add(new GameSettingsViewPerk(newPerk, false));
                        }

                        // Upgrades
                        {
                            var toModify = UpgradesManagement.FirstOrDefault(x => x.Perk.StringId == newPerk.StringId);
                            if (newPerk.FirstLevel == false || newPerk.Upgrade == false)
                                UpgradesManagement.Remove(toModify);
                            else if (toModify != null && toModify.Perk != null)
                            {
                                toModify.Perk.Name = newPerk.Name;
                                toModify.Perk.FirstLevel = newPerk.FirstLevel;
                                toModify.Perk.Upgrade = newPerk.Upgrade;
                                toModify.Perk = newPerk;
                            }
                            else
                                UpgradesManagement.Add(new GameSettingsViewPerk(newPerk, false));
                        }
                    }
                }
            }
        }

        private void OnDamageTintColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            var project = ProjectContext;

            var tempPlayerTakeDamage = project.TakeDamage.Clone();
            tempPlayerTakeDamage.TakeDamageColorR = (int)colorPicker.Color.RGB_R;
            tempPlayerTakeDamage.TakeDamageColorG = (int)colorPicker.Color.RGB_G;
            tempPlayerTakeDamage.TakeDamageColorB = (int)colorPicker.Color.RGB_B;
            project.TakeDamage = tempPlayerTakeDamage;
        }

        private void OnScoreColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            var project = ProjectContext;

            var temp = project.Garbage.Clone();
            temp.ScoreColorR = (int)colorPicker.Color.RGB_R;
            temp.ScoreColorG = (int)colorPicker.Color.RGB_G;
            temp.ScoreColorB = (int)colorPicker.Color.RGB_B;
            project.Garbage = temp;
        }

        private void OnDropDamageColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            var project = ProjectContext;

            var temp = project.Garbage.Clone();
            temp.DropDamageColorA = (int)colorPicker.Color.A;
            temp.DropDamageColorR = (int)colorPicker.Color.RGB_R;
            temp.DropDamageColorG = (int)colorPicker.Color.RGB_G;
            temp.DropDamageColorB = (int)colorPicker.Color.RGB_B;
            project.Garbage = temp;
        }

        private void OnDropSpeedColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            var project = ProjectContext;

            var temp = project.Garbage.Clone();
            temp.DropSpeedColorA = (int)colorPicker.Color.A;
            temp.DropSpeedColorR = (int)colorPicker.Color.RGB_R;
            temp.DropSpeedColorG = (int)colorPicker.Color.RGB_G;
            temp.DropSpeedColorB = (int)colorPicker.Color.RGB_B;
            project.Garbage = temp;
        }

        private void OnDropOvershieldColor_ColorPicker_ColorChanged(object sender, RoutedEventArgs e)
        {
            var colorPicker = (PortableColorPicker)sender;
            var project = ProjectContext;

            var temp = project.Garbage.Clone();
            temp.DropOvershieldColorR = (int)colorPicker.Color.RGB_R;
            temp.DropOvershieldColorG = (int)colorPicker.Color.RGB_G;
            temp.DropOvershieldColorB = (int)colorPicker.Color.RGB_B;
            project.Garbage = temp;
        }

        // XP Orb
        private void GenerateXPRangeUI()
        {
            XPRangeInputList.Children.Clear();

            if (ProjectContext.XPOrb.XPRange.Count == 0)
                return;

            int lastRangeMax = 1;
            for (var i = 0; i < ProjectContext.XPOrb.XPRange.Count; i++)
            {
                var tempGrid = new Grid();
                tempGrid.Margin = new Thickness(0, 6, 0, 0);

                var tempBorder = new Border();
                tempBorder.BorderThickness = new Thickness(1);
                tempBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B3B3B"));

                var tempStackPanel = new StackPanel();
                tempStackPanel.Margin = new Thickness(12);

                // Delete
                var deleteBtn = new Button();
                deleteBtn.Width = 20;
                deleteBtn.Height = 20;
                deleteBtn.Margin = new Thickness(0, 0, 0, 12);
                deleteBtn.HorizontalAlignment = HorizontalAlignment.Right;

                var closeIconImg = new Image();
                closeIconImg.Source = new BitmapImage(new Uri("/Resources/Icons/Close/Close_red_16x.png", UriKind.Relative));
                closeIconImg.Width = 12;
                closeIconImg.Height = 12;

                deleteBtn.Content = closeIconImg;
                deleteBtn.ToolTip = "Delete";
                deleteBtn.Tag = i;
                deleteBtn.Click += (object sender, RoutedEventArgs e) =>
                {
                    var index = (int)((Button)sender).Tag;
                    ProjectContext.XPOrb.XPRange.RemoveAt(index);
                    GenerateXPRangeUI();
                };

                var tempRangeGrid = new Grid();
                tempRangeGrid.Margin = new Thickness(0, 0, 0, 12);
                tempRangeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tempRangeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var tempRangeTextBlock = new TextBlock();
                tempRangeTextBlock.Text = "Range";
                tempRangeTextBlock.SetValue(Grid.ColumnProperty, 0);

                var tempSubRangeGrid = new Grid();
                tempSubRangeGrid.SetValue(Grid.ColumnProperty, 1);
                tempSubRangeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tempSubRangeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
                tempSubRangeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                var tempRangeTextBox = new TextBox();
                tempRangeTextBox.Text = lastRangeMax.ToString();
                tempRangeTextBox.IsEnabled = false;
                tempRangeTextBox.SetValue(Grid.ColumnProperty, 0);

                var tempRangeTextBlockSeparator = new TextBlock();
                tempRangeTextBlockSeparator.Margin = new Thickness(12, 0, 12, 0);
                tempRangeTextBlockSeparator.Text = "-";
                tempRangeTextBlockSeparator.SetValue(Grid.ColumnProperty, 1);

                var tempRangeTextBox2 = new TextBox();
                lastRangeMax = ProjectContext.XPOrb.XPRange[i].Range + 1; // Update lastRangeMax
                tempRangeTextBox2.Text = ProjectContext.XPOrb.XPRange[i].Range.ToString();
                tempRangeTextBox2.Tag = i;
                tempRangeTextBox2.SetValue(Grid.ColumnProperty, 2);
                tempRangeTextBox2.LostFocus += (object sender, RoutedEventArgs e) => GenerateXPRangeUI();
                tempRangeTextBox2.TextChanged += (object sender, TextChangedEventArgs e) =>
                {
                    var s = (TextBox)sender;
                    ProjectContext.XPOrb.XPRange[(int)s.Tag].Range = int.Parse(s.Text, CultureInfo.InvariantCulture);
                };

                tempSubRangeGrid.Children.Add(tempRangeTextBox);
                tempSubRangeGrid.Children.Add(tempRangeTextBlockSeparator);
                tempSubRangeGrid.Children.Add(tempRangeTextBox2);

                tempRangeGrid.Children.Add(tempRangeTextBlock);
                tempRangeGrid.Children.Add(tempSubRangeGrid);

                // Sprite
                var spriteInput = new LabelSpriteFactorySelector();
                spriteInput.Label = "Sprite";
                spriteInput.Text = ProjectContext.XPOrb.XPRange[i].Sprite;
                spriteInput.Tag = i;
                spriteInput.TextChanged += (object sender, TextChangedEventArgs e) =>
                {
                    var s = (LabelSpriteFactorySelector)sender;
                    ProjectContext.XPOrb.XPRange[(int)s.Tag].Sprite = s.Text;
                };

                tempStackPanel.Children.Add(deleteBtn);
                tempStackPanel.Children.Add(tempRangeGrid);
                tempStackPanel.Children.Add(spriteInput);

                tempGrid.Children.Add(tempBorder);
                tempGrid.Children.Add(tempStackPanel);
                XPRangeInputList.Children.Add(tempGrid);
            }
        }

        private void OnAddXPOrbRange_Click_Button(object sender, RoutedEventArgs e)
        {
            ProjectContext.XPOrb.XPRange.Add(new XPOrbRange());
            GenerateXPRangeUI();

            // Open the select window of latest the input
            /*
            var newInputGrid = SoundsInputList.Children.OfType<Grid>().LastOrDefault();
            if (newInputGrid != null)
            {
                var newInput = newInputGrid.Children.OfType<LabelFileSelector>().FirstOrDefault();
                newInput?.OpenFileDialog();
            }
            */
        }

        // Window
        private void Save()
        {
            IsEnabled = false;

            ProjectContext.DefaultWeapons = WeaponsManagement.Where(i => i.IsSelected).Select(i => i.Weapon).ToList();
            ProjectContext.DefaultPerks = PerksManagement.Where(i => i.IsSelected).Select(i => i.Perk).ToList();
            ProjectContext.ShopPerks = UpgradesManagement.Where(i => i.IsSelected).Select(i => i.Perk).ToList();

            // Save to file
            ProjectContext.SaveCommand.Execute(null);
            IsEnabled = true;
        }

        private void OnOk_Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Save();
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }

        private void OnSaveAndContinue_Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Save();
        }

        private void IsCancel(object sender, System.Windows.RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Window.GetWindow(this).Owner?.Focus();
        }
    }
}
