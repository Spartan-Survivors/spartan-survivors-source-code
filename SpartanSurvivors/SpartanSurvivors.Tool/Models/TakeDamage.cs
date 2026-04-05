using System;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class TakeDamage : CustomViewModel, ICloneable
    {
        [DataMember(Name = "TakeDamageDuration", Order = 7)]
        private float _takeDamageDuration = 200f;
        public float TakeDamageDuration
        {
            get => _takeDamageDuration;
            set
            {
                SetPropertyValue(ref _takeDamageDuration, value, nameof(TakeDamageDuration));
            }
        }

        [DataMember(Name = "TakeDamageDeathDuration", Order = 6)]
        private float _takeDamageDeathDuration = 200f;
        public float TakeDamageDeathDuration
        {
            get => _takeDamageDeathDuration;
            set
            {
                SetPropertyValue(ref _takeDamageDeathDuration, value, nameof(TakeDamageDeathDuration));
            }
        }

        // With shield
        [DataMember(Name = "TakeDamageColorShieldR", Order = 5)]
        private int _takeDamageColorShieldR = 255;
        public int TakeDamageColorShieldR
        {
            get => _takeDamageColorShieldR;
            set
            {
                SetPropertyValue(ref _takeDamageColorShieldR, value, nameof(TakeDamageColorShieldR));
            }
        }

        [DataMember(Name = "TakeDamageColorShieldG", Order = 4)]
        private int _takeDamageColorShieldG = 0;
        public int TakeDamageColorShieldG
        {
            get => _takeDamageColorShieldG;
            set
            {
                SetPropertyValue(ref _takeDamageColorShieldG, value, nameof(TakeDamageColorShieldG));
            }
        }

        [DataMember(Name = "TakeDamageColorShieldB", Order = 3)]
        private int _takeDamageColorShieldB = 0;
        public int TakeDamageColorShieldB
        {
            get => _takeDamageColorShieldB;
            set
            {
                SetPropertyValue(ref _takeDamageColorShieldB, value, nameof(TakeDamageColorShieldB));
            }
        }

        // No shield
        [DataMember(Name = "TakeDamageColorR", Order = 2)]
        private int _takeDamageColorR = 255;
        public int TakeDamageColorR
        {
            get => _takeDamageColorR;
            set
            {
                SetPropertyValue(ref _takeDamageColorR, value, nameof(TakeDamageColorR));
            }
        }

        [DataMember(Name = "TakeDamageColorG", Order = 1)]
        private int _takeDamageColorG = 0;
        public int TakeDamageColorG
        {
            get => _takeDamageColorG;
            set
            {
                SetPropertyValue(ref _takeDamageColorG, value, nameof(TakeDamageColorG));
            }
        }

        [DataMember(Name = "TakeDamageColorB", Order = 0)]
        private int _takeDamageColorB = 0;
        public int TakeDamageColorB
        {
            get => _takeDamageColorB;
            set
            {
                SetPropertyValue(ref _takeDamageColorB, value, nameof(TakeDamageColorB));
            }
        }

        // Cloning
        public TakeDamage Clone()
        {
            return (TakeDamage)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
