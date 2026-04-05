using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Player : ICloneable
    {
        [DataMember(Order = 1)]
        public int Health { get; set; }

        [DataMember(Order = 2)]
        public float HitboxSensorX { get; set; }

        [DataMember(Order = 3)]
        public float HitboxSensorY { get; set; }

        [DataMember(Order = 4)]
        public float HitboxX { get; set; }

        [DataMember(Order = 5)]
        public float HitboxY { get; set; }

        [DataMember(Order = 6)]
        public string HurtBloodSprite { get; set; }

        [DataMember(Order = 7)]
        public string? HurtSound { get; set; }

        [DataMember(Order = 8)]
        public int Mass { get; set; }

        [DataMember(Order = 9)]
        public string Name { get; set; }

        [DataMember(Order = 10)]
        public int PerkLimit { get; set; }

        [DataMember(Order = 11)]
        public int Shield { get; set; }

        [DataMember(Order = 12)]
        public string? ShieldHurtSound { get; set; }

        [DataMember(Order = 13)]
        public float ShieldRecuperation { get; set; }

        [DataMember(Order = 14)]
        public float ShieldRecuperationSpeed { get; set; }

        [DataMember(Order = 15)]
        public int Speed { get; set; }

        [DataMember(Order = 16)]
        public string Sprite { get; set; }

        [DataMember(Order = 17)]
        public string StringId { get; set; }

        [DataMember(Order = 28)]
        public string WeaponSprite { get; set; }

        [DataMember(Order = 26)]
        public string Weapon { get; set; }

        [DataMember(Order = 29)]
        public string ForbiddenWeapon { get; set; }

        [DataMember(Order = 27)]
        public int WeaponLimit { get; set; }

        [DataMember(Order = 25)]
        public float TakeDamageDuration { get; set; }

        [DataMember(Order = 24)]
        public float TakeDamageDeathDuration { get; set; }

        [DataMember(Order = 23)]
        public int TakeDamageColorShieldR { get; set; }
        [DataMember(Order = 22)]
        public int TakeDamageColorShieldG { get; set; }
        [DataMember(Order = 21)]
        public int TakeDamageColorShieldB { get; set; }

        [DataMember(Order = 20)]
        public int TakeDamageColorR { get; set; }
        [DataMember(Order = 19)]
        public int TakeDamageColorG { get; set; }
        [DataMember(Order = 18)]
        public int TakeDamageColorB { get; set; }

        [DataMember(Order = 30)]
        public string Description { get; set; }

        [DataMember(Order = 31)]
        public string Icon { get; set; }

        [DataMember(Order = 32)]
        public string SmallIcon { get; set; }

        [DataMember(Order = 33)]
        public bool Draft { get; set; } = false;

        [DataMember(Order = 34)]
        public string Perk { get; set; }

        [DataMember(Order = 35)]
        public string ForbiddenPerk { get; set; }

        [DataMember(Order = 36)]
        public float ShieldChargeDelay { get; set; } = 1.0f;

        [DataMember(Order = 37)]
        public string WeaponCursor { get; set; }

        [DataMember(Order = 38)]
        public List<string> CompletedDifficulties { get; set; } = new List<string>();

        // Clone
        public Player Clone()
        {
            var clone = (Player)MemberwiseClone();
            if (this.CompletedDifficulties != null)
                clone.CompletedDifficulties = new System.Collections.Generic.List<string>(this.CompletedDifficulties);
            else
                clone.CompletedDifficulties = new System.Collections.Generic.List<string>();
            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
