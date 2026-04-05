using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    public enum SpawnUnitsOnDeathAnimEnum
    {
        None = 0,
        Ejection = 1,
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Enemy
    {
        [DataMember(Order = 21)]
        public string StringId { get; set; }

        [DataMember(Order = 12)]
        public string Name { get; set; }

        [DataMember(Order = 20)]
        public List<string> Sprites { get; set; }

        [DataMember(Order = 8)]
        public int Health { get; set; } = 0;

        [DataMember(Order = 19)]
        public int Speed { get; set; } = 0;

        [DataMember(Order = 14)]
        public int Score { get; set; } = 0;

        [DataMember(Order = 4)]
        public int Damage { get; set; } = 0;

        [DataMember(Order = 5)]
        public int DamageCooldownDuration { get; set; } = 0;

        [DataMember(Order = 9)]
        public float HitboxX { get; set; } = 0;

        [DataMember(Order = 10)]
        public float HitboxY { get; set; } = 0;

        [DataMember(Order = 22)]
        public int XP { get; set; } = 0;

        [DataMember(Order = 23)]
        public int XPSpawnPercentage { get; set; } = 0;

        [DataMember(Order = 11)]
        public int KnockbackResistance { get; set; } = 0;

        [DataMember(Order = 13)]
        public string Note { get; set; }

        [DataMember(Order = 2)]
        public int BloodColorR { get; set; } = 255;

        [DataMember(Order = 1)]
        public int BloodColorG { get; set; } = 0;

        [DataMember(Order = 0)]
        public int BloodColorB { get; set; } = 0;

        [DataMember(Order = 3)]
        public string? BloodSplashSprite { get; set; } = null;

        [DataMember(Order = 15)]
        public bool SpawnUnitsOnDeath { get; set; } = false;

        [DataMember(Order = 18)]
        public string? SpawnUnitsOnDeathUnitId { get; set; } = null;

        [DataMember(Order = 16)]
        public int SpawnUnitsOnDeathAmount { get; set; } = 0;

        [DataMember(Order = 17)]
        public int SpawnUnitsOnDeathAnim { get; set; } = 0;

        [DataMember(Order = 6)]
        public bool EnableWeapon { get; set; } = false;

        [DataMember(Order = 7)]
        public List<string> EquippedWeaponsIds { get; set; } = null;

        [DataMember(Order = 24)]
        public bool IsBoss { get; set; } = false;

        [DataMember(Order = 25)]
        public float BossOffsetY { get; set; } = 0.0f;
    }
}
