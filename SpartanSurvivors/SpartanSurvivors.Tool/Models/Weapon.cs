using BathrobeCore;
using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Weapon : CustomViewModel, ICloneable, IStringId
    {
        [DataMember(Order = 0)]
        public int Damage { get; set; }

        [DataMember(Order = 1)]
        public bool DamageOnCollision { get; set; } = true;

        [DataMember(Order = 2)]
        public int DelayBetweenBurst { get; set; }

        [DataMember(Order = 3)]
        public float DelayBetweenProjectiles { get; set; }

        [DataMember(Order = 4)]
        public string Description { get; set; }

        [DataMember(Name = "EffectSprite", Order = 5)]
        private string _effectSprite;
        public string EffectSprite
        {
            get => _effectSprite;
            set
            {
                SetPropertyValue(ref _effectSprite, value, nameof(EffectSprite));
            }
        }

        [DataMember(Order = 6)]
        public string EvolutionWeaponId { get; set; } = string.Empty;

        [DataMember(Name = "Explosion", Order = 7)]
        private bool _explosion = false;
        public bool Explosion
        {
            get => _explosion;
            set
            {
                SetPropertyValue(ref _explosion, value, nameof(Explosion));
            }
        }

        [DataMember(Order = 8)]
        public float ExplosionHitboxX { get; set; }

        [DataMember(Order = 9)]
        public float ExplosionHitboxY { get; set; }

        [DataMember(Order = 10)]
        public string ExplosionSound { get; set; }

        [DataMember(Name = "ExplosionSprite", Order = 11)]
        private string _explosionSprite;
        public string ExplosionSprite
        {
            get => _explosionSprite;
            set
            {
                SetPropertyValue(ref _explosionSprite, value, nameof(ExplosionSprite));
            }
        }

        [DataMember(Name = "FirstLevel", Order = 12)]
        private bool _firstLevel = false;
        public bool FirstLevel
        {
            get => _firstLevel;
            set
            {
                SetPropertyValue(ref _firstLevel, value, nameof(FirstLevel));
            }
        }

        [DataMember(Order = 13)]
        public float HitboxX { get; set; }

        [DataMember(Order = 14)]
        public float HitboxY { get; set; }

        [DataMember(Order = 15)]
        public bool IndependentSpriteLifespan { get; set; } = false;

        [DataMember(Order = 16)]
        public bool IsHitSpriteDisable { get; set; } = false;

        [DataMember(Order = 17)]
        public bool IsOnTopOfEverything { get; set; } = false;

        [DataMember(Order = 18)]
        public float Knockback { get; set; }

        [DataMember(Order = 19)]
        public float Lifespan { get; set; } = 10000;

        [DataMember(Name = "Name", Order = 20)]
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                SetPropertyValue(ref _name, value, nameof(Name));
            }
        }

        [DataMember(Order = 21)]
        public int NumberOfBurst { get; set; }

        [DataMember(Name = "NumberOfProjectile", Order = 22)]
        private int _numberOfProjectile = 1;
        public int NumberOfProjectile
        {
            get => _numberOfProjectile;
            set
            {
                SetPropertyValue(ref _numberOfProjectile, value, nameof(NumberOfProjectile));
            }
        }

        [DataMember(Order = 23)]
        public float OffsetX { get; set; }

        [DataMember(Order = 24)]
        public float OffsetY { get; set; }

        [DataMember(Order = 25)]
        public bool OrientedFromEntityDirection { get; set; }

        [DataMember(Order = 26)]
        public int Pierce { get; set; } = 1;

        [DataMember(Order = 27)]
        public int ProjectileBehaviorType { get; set; }

        [DataMember(Order = 28)]
        public float ProjectileCurveAngleX { get; set; }

        [DataMember(Order = 29)]
        public float ProjectileCurveAngleY { get; set; }

        [DataMember(Name = "ProjectileTrajectoryType", Order = 30)]
        private int _projectileTrajectoryType = 0;
        public int ProjectileTrajectoryType
        {
            get => _projectileTrajectoryType;
            set
            {
                SetPropertyValue(ref _projectileTrajectoryType, value, nameof(ProjectileTrajectoryType));
            }
        }

        [DataMember(Order = 31)]
        public int ProjectileType { get; set; } = 0;

        [DataMember(Order = 32)]
        public float ReloadDelay { get; set; } = 10000;

        [DataMember(Order = 33)]
        public bool SoundOncePerBurst { get; set; } = false;

        [DataMember(Order = 34)]
        public ObservableCollection<string> Sounds { get; set; }

        [DataMember(Order = 35)]
        public float Speed { get; set; }

        [DataMember(Order = 36)]
        public float Spread { get; set; }

        [DataMember(Order = 37)]
        public bool SpreadBehavior2 { get; set; }

        [DataMember(Order = 38)]
        public int SpreadDistribution { get; set; }

        [DataMember(Order = 39)]
        public int SpreadDistributionPosition { get; set; }

        [DataMember(Order = 40)]
        public float SpreadRad { get; set; }

        [DataMember(Order = 41)]
        public string Sprite { get; set; }

        [DataMember(Order = 42)]
        public string StringId { get; set; }

        [DataMember(Name = "Type", Order = 43)]
        private int _type;
        public int Type
        {
            get => _type;
            set
            {
                SetPropertyValue(ref _type, value, nameof(Type));
            }
        }

        [DataMember(Order = 44)]
        public bool AreaFollowEntityPosition { get; set; } = false;

        [DataMember(Name = "ExplosionOnPiercing", Order = 46)]
        private bool _explosionOnPiercing = false;
        public bool ExplosionOnPiercing
        {
            get => _explosionOnPiercing;
            set
            {
                SetPropertyValue(ref _explosionOnPiercing, value, nameof(ExplosionOnPiercing));
            }
        }

        [DataMember(Order = 47)]
        public float ExplosionOnPiercingDelay { get; set; } = 0.0f;

        [DataMember(Order = 48)]
        public bool HideExplosionCrater { get; set; } = false;

        [DataMember(Order = 49)]
        public bool DestroyOtherProjectiles { get; set; } = false;

        [DataMember(Order = 50)]
        public bool IsAudioOncePerActivation { get; set; } = false;

        [DataMember(Order = 51)]
        public bool IsHuman { get; set; } = false;

        [DataMember(Order = 52)]
        public bool IsCovenant { get; set; } = false;

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (Sounds == null)
                Sounds = new ObservableCollection<string>();
        }

        public void UpdateData()
        {
            SpreadRad = MathExtended.DegToRad(Spread);

            if (!(NumberOfProjectile > 1))
            {
                SpreadDistribution = 0;
                SpreadDistributionPosition = 0;
            }
        }

        public Weapon()
        {
            StringId = Guid.NewGuid().ToString();
            Sounds = new ObservableCollection<string>();
        }

        public Weapon Clone()
        {
            var clone = (Weapon)MemberwiseClone();
            clone.Sounds = [.. Sounds];

            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
