using System;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Perk : CustomViewModel, ICloneable, IStringId
    {
        [DataMember(Order = 0)]
        public string StringId { get; set; }

        [DataMember(Name = "Name", Order = 1)]
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                SetPropertyValue(ref _name, value, nameof(Name));
            }
        }

        [DataMember(Order = 2)]
        public string Description { get; set; }

        [DataMember(Order = 3)]
        public string Sprite { get; set; }

        [DataMember(Name = "FirstLevel", Order = 4)]
        private bool _firstLevel = true;
        public bool FirstLevel
        {
            get => _firstLevel;
            set
            {
                SetPropertyValue(ref _firstLevel, value, nameof(FirstLevel));
            }
        }

        [DataMember(Name = "Upgrade", Order = 27)]
        private bool _upgrade = false;
        public bool Upgrade
        {
            get => _upgrade;
            set
            {
                SetPropertyValue(ref _upgrade, value, nameof(Upgrade));
            }
        }

        [DataMember(Order = 6)]
        public int SP { get; set; } = 0;

        [DataMember(Order = 7)]
        public string EvolutionPerkId { get; set; } = string.Empty;

        // Player properties that may be affected
        [DataMember(Order = 8)]
        public int PlayerHealthAmountPercentage { get; set; } = 0;

        [DataMember(Order = 9)]
        public int PlayerShieldAmountPercentage { get; set; } = 0;

        [DataMember(Order = 10)]
        public int PlayerShieldRecuperationPercentage { get; set; } = 0;

        [DataMember(Order = 11)]
        public int PlayerShieldRecuperationSpeedPercentage { get; set; } = 0;

        [DataMember(Order = 12)]
        public int PlayerSpeedPercentage { get; set; } = 0;

        [DataMember(Order = 13)]
        public int PlayerMagnetism { get; set; } = 0;

        // Weapon properties that can be affected
        [DataMember(Order = 14)]
        public int WeaponDamagePercentage { get; set; } = 0;

        [DataMember(Order = 15)]
        public int WeaponSpeedPercentage { get; set; } = 0;

        [DataMember(Order = 16)]
        public int WeaponKnockbackPercentage { get; set; } = 0;

        [DataMember(Order = 17)]
        public int WeaponNumberOfProjectile { get; set; } = 0;

        [DataMember(Order = 18)]
        public int WeaponNumberOfProjectilePerBurst { get; set; } = 0;

        [DataMember(Order = 19)]
        public int WeaponAoEPercentage { get; set; } = 0;

        [DataMember(Order = 20)]
        public int WeaponCooldownPercentage { get; set; } = 0;

        [DataMember(Order = 28)]
        public int WeaponDelayBetweenProjectilePercentage { get; set; } = 0;

        // Properties of enemies & waves that can be affected
        [DataMember(Order = 21)]
        public int WaveDamagePercentage { get; set; } = 0;

        [DataMember(Order = 22)]
        public int WaveSpeedPercentage { get; set; } = 0;

        [DataMember(Order = 23)]
        public int WaveKnockbackResistancePercentage { get; set; } = 0;

        [DataMember(Order = 24)]
        public int WaveFrequencySpawnPercentage { get; set; } = 0;

        [DataMember(Order = 25)]
        public int WaveAmountAverageAndMax { get; set; } = 0;

        [DataMember(Order = 26)]
        public int WaveDamageCooldownPercentage { get; set; } = 0;

        [DataMember(Order = 29)]
        public int WeaponNumberOfBurst { get; set; } = 0;

        [DataMember(Order = 30)]
        public int XPPercentage { get; set; } = 0;

        [DataMember(Order = 31)]
        public int XPSpawnRatePercentage { get; set; } = 0;

        [DataMember(Order = 32)]
        public int ScorePercentage { get; set; } = 0;

        [DataMember(Order = 33)]
        public float WaveHealthPercentage { get; set; } = 0;

        [DataMember(Name = "Global", Order = 5)]
        private bool _global = false;
        public bool Global
        {
            get => _global;
            set
            {
                SetPropertyValue(ref _global, value, nameof(Global));
            }
        }

        // Constructor
        public Perk()
        {
            StringId = Guid.NewGuid().ToString();
        }

        // Cloning
        public Perk Clone()
        {
            return (Perk)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
