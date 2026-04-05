using BathrobeCore.Utilities;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Helpers
{
    [DataContract(Name = "Game", Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Tool")]
    public class GameData
    {
        [DataMember(Order = 0)]
        public List<string> DefaultPerks;

        [DataMember(Order = 1)]
        public List<string> DefaultWeapons;

        [DataMember(Order = 2)]
        public List<Enemy> Enemies;

        [DataMember(Order = 3)]
        public Garbage Garbage = new Garbage();

        [DataMember(Order = 4)]
        public List<Perk> Perks;

        [DataMember(Order = 5)]
        public List<Player> Players;

        [DataMember(Order = 6)]
        public Rank Rank = new Rank();

        [DataMember(Order = 7)]
        public List<Scene> Scenes;

        [DataMember(Order = 8)]
        public List<string> ShopPerks;

        [DataMember(Order = 9)]
        public TakeDamage TakeDamage = new TakeDamage();

        [DataMember(Order = 10)]
        public List<Weapon> Weapons;

        [DataMember(Order = 11)]
        public XPOrb XPOrb = new XPOrb();

        [DataMember(Order = 12)]
        public List<Difficulty> Difficulties;

        // Dictionary is better for performance
        public Dictionary<string, Enemy> EnemiesDictionary;

        // Dictionary is better for performance
        public Dictionary<string, Weapon> WeaponsDictionary;

        // Dictionary is better for performance
        public Dictionary<string, Perk> PerksDictionary;

        // Dictionary is better for performance
        public Dictionary<string, Difficulty> DifficultiesDictionary;

        // Dictionary is better for performance
        public Dictionary<string, Player> PlayersDictionary;

        public static GameData Load(string file)
        {
            return Serializer.FromFile<GameData>(file);
        }

        public void InitDictionaries()
        {
            EnemiesDictionary = Enemies.ToDictionary(key => key.StringId, value => value);
            WeaponsDictionary = Weapons.ToDictionary(key => key.StringId, value => value);
            PerksDictionary = Perks.ToDictionary(key => key.StringId, value => value);
            DifficultiesDictionary = Difficulties.ToDictionary(key => key.StringId, value => value);
            PlayersDictionary = Players.ToDictionary(key => key.StringId, value => value);
        }
    }
}
