using SpartanSurvivors.Tool.Models;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool
{
    [DataContract(Name = "Game")]
    public class SpartanSurvivorsFile
    {
        [DataMember(Order = 0)]
        public List<string> DefaultPerks = new List<string>();

        [DataMember(Order = 1)]
        public List<string> DefaultWeapons = new List<string>();

        [DataMember(Order = 2)]
        public List<Enemy> Enemies = new List<Enemy>();

        [DataMember(Order = 3)]
        public Garbage Garbage = new Garbage();

        [DataMember(Order = 4)]
        public List<Perk> Perks = new List<Perk>();

        [DataMember(Order = 5)]
        public List<Player> Players = new List<Player>();

        [DataMember(Order = 6)]
        public Rank Rank = new Rank();

        [DataMember(Order = 7)]
        public List<Scene> Scenes = new List<Scene>();

        [DataMember(Order = 8)]
        public List<string> ShopPerks = new List<string>();

        [DataMember(Order = 9)]
        public TakeDamage TakeDamage = new TakeDamage();

        [DataMember(Order = 10)]
        public List<Weapon> Weapons = new List<Weapon>();

        [DataMember(Order = 11)]
        public XPOrb XPOrb = new XPOrb();

        [DataMember(Order = 12)]
        public List<Difficulty> Difficulties = new List<Difficulty>();
    }
}
