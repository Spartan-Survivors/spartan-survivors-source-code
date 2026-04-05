using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    public enum SpreadDistribution
    {
        Random = 0,
        EqualDistribution = 1,
    }

    public enum SpreadDistributionPosition
    {
        Top = 0,
        Middle = 1,
        Bottom = 1,
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Weapon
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

        [DataMember(Order = 5)]
        public string EffectSprite { get; set; }

        [DataMember(Order = 6)]
        public string EvolutionWeaponId { get; set; } = string.Empty;

        [DataMember(Order = 7)]
        public bool Explosion { get; set; } = false;

        [DataMember(Order = 8)]
        public float ExplosionHitboxX { get; set; }

        [DataMember(Order = 9)]
        public float ExplosionHitboxY { get; set; }

        [DataMember(Order = 10)]
        public string ExplosionSound { get; set; }

        [DataMember(Order = 11)]
        public string ExplosionSprite { get; set; }

        [DataMember(Order = 12)]
        public bool FirstLevel { get; set; } = true;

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
        public float Lifespan { get; set; }

        [DataMember(Order = 20)]
        public string Name { get; set; }

        [DataMember(Order = 21)]
        public int NumberOfBurst { get; set; }

        [DataMember(Order = 22)]
        public int NumberOfProjectile { get; set; } = 1;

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

        [DataMember(Order = 30)]
        public int ProjectileTrajectoryType { get; set; } = 0;

        [DataMember(Order = 31)]
        public int ProjectileType { get; set; } = 0;

        [DataMember(Order = 32)]
        public float ReloadDelay { get; set; }

        [DataMember(Order = 33)]
        public bool SoundOncePerBurst { get; set; } = false;

        [DataMember(Order = 34)]
        public List<string> Sounds { get; set; }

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

        [DataMember(Order = 43)]
        public int Type { get; set; }

        [DataMember(Order = 44)]
        public bool AreaFollowEntityPosition { get; set; } = false;

        [DataMember(Order = 46)]
        public bool ExplosionOnPiercing { get; set; } = false;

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
    }
}
