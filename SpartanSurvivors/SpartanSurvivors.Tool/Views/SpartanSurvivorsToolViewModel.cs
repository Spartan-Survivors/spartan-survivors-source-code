using Catel.Linq;
using Catel.MVVM;
using SpartanSurvivors.Tool.Documents;
using SpartanSurvivors.Tool.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SpartanSurvivors.Tool.Views
{
    public class SpartanSurvivorsToolViewModel : ViewModel
    {
        public event PropertyChangedEventHandler DocumentChanged;

        public event EventHandler SaveEvent;
        public event EventHandler SaveWeakEvent;
        public Action<string, bool?> RunAction;

        public ICommand SaveCommand;
        public ICommand SaveWeakCommand;

        private bool _documentIsLoaded = false;
        public bool DocumentIsLoaded
        {
            get => _documentIsLoaded;
            set
            {
                SetPropertyValue(ref _documentIsLoaded, value, nameof(DocumentIsLoaded));
                InvokeDocumentChanged();
            }
        }

        public void InvokeDocumentChanged()
        {
            DocumentChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DocumentChanged)));
        }

        private string _logOutput;
        public string LogOutput
        {
            get => _logOutput;
            set
            {
                SetPropertyValue(ref _logOutput, value, nameof(LogOutput));
            }
        }

        private ObservableCollection<Player> _players = new ObservableCollection<Player>();
        public ObservableCollection<Player> Players
        {
            get => _players;
            private set
            {
                SetPropertyValue(ref _players, value, nameof(Players));
            }
        }

        private Garbage _garbage = new Garbage();
        public Garbage Garbage
        {
            get => _garbage;
            set
            {
                SetPropertyValue(ref _garbage, value, nameof(Garbage));
            }
        }

        private XPOrb _xpOrb = new XPOrb();
        public XPOrb XPOrb
        {
            get => _xpOrb;
            private set
            {
                SetPropertyValue(ref _xpOrb, value, nameof(XPOrb));
            }
        }

        private TakeDamage _takeDamage = new TakeDamage();
        public TakeDamage TakeDamage
        {
            get => _takeDamage;
            set
            {
                SetPropertyValue(ref _takeDamage, value, nameof(TakeDamage));
            }
        }

        private Rank _rank = new Rank();
        public Rank Rank
        {
            get => _rank;
            private set
            {
                SetPropertyValue(ref _rank, value, nameof(Rank));
            }
        }

        private ObservableCollection<Scene> _scenes = new ObservableCollection<Scene>();
        public ObservableCollection<Scene> Scenes
        {
            get => _scenes;
            private set
            {
                SetPropertyValue(ref _scenes, value, nameof(Scenes));
            }
        }

        private ObservableCollection<Enemy> _enemies = new ObservableCollection<Enemy>();
        public ObservableCollection<Enemy> Enemies
        {
            get => _enemies;
            private set
            {
                SetPropertyValue(ref _enemies, value, nameof(Enemies));
            }
        }

        private ObservableCollection<Weapon> _weapons = new ObservableCollection<Weapon>();
        public ObservableCollection<Weapon> Weapons
        {
            get => _weapons;
            private set
            {
                SetPropertyValue(ref _weapons, value, nameof(Weapons));
            }
        }

        private List<Weapon> _defaultWeapons = new List<Weapon>();
        public List<Weapon> DefaultWeapons
        {
            get => _defaultWeapons;
            set
            {
                SetPropertyValue(ref _defaultWeapons, value, nameof(DefaultWeapons));
            }
        }

        private ObservableCollection<Perk> _perks = new ObservableCollection<Perk>();
        public ObservableCollection<Perk> Perks
        {
            get => _perks;
            private set
            {
                SetPropertyValue(ref _perks, value, nameof(Perks));
            }
        }

        private List<Perk> _defaultPerks = new List<Perk>();
        public List<Perk> DefaultPerks
        {
            get => _defaultPerks;
            set
            {
                SetPropertyValue(ref _defaultPerks, value, nameof(DefaultPerks));
            }
        }

        private List<Perk> _shopPerks = new List<Perk>();
        public List<Perk> ShopPerks
        {
            get => _shopPerks;
            set
            {
                SetPropertyValue(ref _shopPerks, value, nameof(ShopPerks));
            }
        }

        public List<Weapon> WeaponsFilteredFirstLevel { get; set; }
        public List<Perk> PerksFilteredFirstLevel { get; set; }
        public List<Perk> PerksFilteredUpgrade { get; set; }

        private ObservableCollection<Difficulty> _difficulties = new ObservableCollection<Difficulty>();
        public ObservableCollection<Difficulty> Difficulties
        {
            get => _difficulties;
            private set
            {
                SetPropertyValue(ref _difficulties, value, nameof(Difficulties));
            }
        }

        public SpartanSurvivorsToolViewModel()
        {
            SaveCommand = new Command(() => SaveEvent?.Invoke(this, EventArgs.Empty));
            SaveWeakCommand = new Command(() => SaveWeakEvent?.Invoke(this, EventArgs.Empty));
        }

        public void UpdateItem<T>(ObservableCollection<T> collection, T data) where T : IStringId
        {
            var item = collection.FirstOrDefault(x => x.StringId == data.StringId);
            if (item == null)
            {
                MessageBox.Show("Can't find the item to update it. Maybe you already delete it? Do nothing.");
            }
            else
            {
                var index = collection.IndexOf(item);
                if (index > -1)
                    collection[index] = data;
                else
                    MessageBox.Show("Can't find the item index to update it. Maybe you already delete it? Do nothing.");
            }
        }

        public static void OpenWindowPanel<T>(string guid, string title, T newEditor, Window owner = null)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.Content is FrameworkElement content
                    && content.DataContext is IAssetEditor editor
                    && editor.Guid == guid)
                {
                    window.Activate();
                    return;
                }
            }

            var win = new Window()
            {
                Content = newEditor,
                Title = title,
                Owner = owner == null ? Application.Current.MainWindow : owner,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Style = Application.Current.FindResource("CustomWindowStyle") as Style
            };

            win.Show();
            return;
        }

        public SpartanSurvivorsFile GetDocumentContent(Document<SpartanSurvivorsFile> document)
        {
            var existingEnemiesIds = Enemies.Select(w => w.StringId).ToList();
            var existingWeaponsIds = Weapons.Select(w => w.StringId).ToList();
            var existingPerksIds = Perks.Select(w => w.StringId).ToList();

            // Check waves
            for (var i = 0; i < Scenes.Count(); i++)
            {
                for (var j = 0; j < Scenes[i].Waves.Count(); j++)
                {
                    for (var k = 0; k < Scenes[i].Waves[j].Enemies.Count(); k++)
                    {
                        if (!existingEnemiesIds.Contains(Scenes[i].Waves[j].Enemies[k].EnemyStringId))
                        {
                            // Remove it
                            Scenes[i].Waves[j].Enemies.RemoveAt(k);
                            // Decrement k after removal to ensure no enemy is skipped
                            k--;
                        }
                    }
                }
            }

            // Check ranks
            for (var i = 0; i < Rank.Levels.Count(); i++)
            {
                if (Rank.Levels[i].WeaponId != null)
                {
                    if (!existingWeaponsIds.Contains(Rank.Levels[i].WeaponId))
                        Rank.Levels[i].WeaponId = null;
                }

                if (Rank.Levels[i].PerkId != null)
                {
                    if (!existingPerksIds.Contains(Rank.Levels[i].PerkId))
                        Rank.Levels[i].PerkId = null;
                }
            }

            // Check weapons, update to precalculate deg to rad conversion
            foreach (var weapon in Weapons)
            {
                weapon.UpdateData();
            }

            // Check weapons evolutions
            for (var i = 0; i < Weapons.Count(); i++)
            {
                // Reset it to none if weapon doesn't exist anymore
                if (!existingWeaponsIds.Contains(Weapons[i].EvolutionWeaponId))
                    Weapons[i].EvolutionWeaponId = "";
            }

            // Check perks evolutions
            for (var i = 0; i < Perks.Count(); i++)
            {
                // Reset it to none if weapon doesn't exist anymore
                if (!existingPerksIds.Contains(Perks[i].EvolutionPerkId))
                    Perks[i].EvolutionPerkId = "";
            }

            // Check enemies spawn on death
            for (var i = 0; i < Enemies.Count(); i++)
            {
                if (Enemies[i].SpawnUnitsOnDeathUnitId != null)
                    if (!existingEnemiesIds.Contains(Enemies[i].SpawnUnitsOnDeathUnitId))
                        Enemies[i].SpawnUnitsOnDeathUnitId = "";
            }

            // General
            // Save default weapons & remove duplicate
            var defaultWeaponsId = DefaultWeapons.Select(w => w.StringId).Distinct().ToList();
            defaultWeaponsId.Where(x => existingWeaponsIds.Contains(x));

            // Save default perks & remove duplicate
            var defaultPerksId = DefaultPerks.Select(w => w.StringId).Distinct().ToList();
            var shopPerksId = ShopPerks.Select(w => w.StringId).Distinct().ToList();
            defaultWeaponsId.Where(x => existingPerksIds.Contains(x));

            // Check players
            for (var i = 0; i < Players.Count(); i++)
            {
                // Default weapon
                if (!existingWeaponsIds.Contains(Players[i].Weapon))
                {
                    if (existingWeaponsIds.Count() > 0)
                        Players[i].Weapon = existingWeaponsIds[0];
                    else
                        Players[i].Weapon = null;
                }

                // Forbidden weapon
                if (!existingWeaponsIds.Contains(Players[i].ForbiddenWeapon))
                    Players[i].ForbiddenWeapon = null;
            }

            return new SpartanSurvivorsFile
            {
                Players = Players.ToList(),
                Garbage = Garbage,
                XPOrb = XPOrb,
                TakeDamage = TakeDamage,
                Rank = Rank,
                Scenes = Scenes.ToList(),
                Enemies = Enemies.ToList(),
                Weapons = Weapons.ToList(),
                DefaultWeapons = defaultWeaponsId,
                Perks = Perks.ToList(),
                DefaultPerks = defaultPerksId,
                ShopPerks = shopPerksId,
                Difficulties = Difficulties.ToList(),
            };
        }

        public void SetDocumentContent(Document<SpartanSurvivorsFile> document)
        {
            var data = document.Content;
            Garbage = data.Garbage;
            XPOrb = data.XPOrb;
            TakeDamage = data.TakeDamage;
            Rank = data.Rank;
            Players = data.Players == null ? new ObservableCollection<Player>() : new ObservableCollection<Player>(data.Players);
            Scenes = new ObservableCollection<Scene>(data.Scenes);
            Enemies = new ObservableCollection<Enemy>(data.Enemies);
            Weapons = new ObservableCollection<Weapon>(data.Weapons);
            DefaultWeapons = new List<Weapon>(Weapons.Where(x => data.DefaultWeapons.Contains(x.StringId)));
            Perks = new ObservableCollection<Perk>(data.Perks);
            DefaultPerks = new List<Perk>(Perks.Where(x => data.DefaultPerks.Contains(x.StringId)));
            ShopPerks = new List<Perk>(Perks.Where(x => data.ShopPerks.Contains(x.StringId)));
            Difficulties = new ObservableCollection<Difficulty>(data.Difficulties);

            // RaisePropertyChanged is needed for ObservableCollection & Properties
            _takeDamage.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(TakeDamage));
            _garbage.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(Garbage));
            _xpOrb.PropertyChanged += (_, _) => RaisePropertyChanged(nameof(XPOrb));

            _players.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(Players));
            _scenes.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(Scenes));
            _enemies.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(Enemies));
            _weapons.CollectionChanged += (_, _) =>
            {
                WeaponsFilteredFirstLevel = new List<Weapon>(Weapons.Where(x => x.FirstLevel));

                RaisePropertyChanged(nameof(WeaponsFilteredFirstLevel));
                RaisePropertyChanged(nameof(Weapons));
            };
            _perks.CollectionChanged += (_, _) =>
            {
                PerksFilteredFirstLevel = new List<Perk>(Perks.Where(x => x.FirstLevel && !x.Upgrade));
                PerksFilteredUpgrade = new List<Perk>(Perks.Where(x => x.Upgrade && x.FirstLevel));

                RaisePropertyChanged(nameof(PerksFilteredFirstLevel));
                RaisePropertyChanged(nameof(PerksFilteredUpgrade));
                RaisePropertyChanged(nameof(Perks));
            };

            // Filter
            WeaponsFilteredFirstLevel = new List<Weapon>(Weapons.Where(x => x.FirstLevel));
            RaisePropertyChanged(nameof(WeaponsFilteredFirstLevel));

            PerksFilteredFirstLevel = new List<Perk>(Perks.Where(x => x.FirstLevel && !x.Upgrade));
            PerksFilteredUpgrade = new List<Perk>(Perks.Where(x => x.Upgrade && x.FirstLevel));
            RaisePropertyChanged(nameof(PerksFilteredFirstLevel));
            RaisePropertyChanged(nameof(PerksFilteredUpgrade));

            DocumentIsLoaded = true;
        }
    }
}
