using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System;

namespace SpartanSurvivors.Shared.Components.WeaponData
{
    public enum WeaponType
    {
        Projectile = 0,
        Area = 1,
    }

    public enum WeaponProjectileType
    {
        Default = 0,
    }

    public enum WeaponProjectileTrajectoryType
    {
        Straight = 0,
        Curve = 1,
    }

    public enum WeaponProjectionType
    {
        Single = 0,
        Burst = 1,
    }

    public enum WeaponProjectileBehavior
    {
        RandomDirection = 0,
        RandomOpponent = 1,
        Closest = 2,
        StraightLine = 3,
        StraightLineAlternative = 4,
    }
}

namespace SpartanSurvivors.Shared.Components
{
    public class WeaponComponent : ICloneable
    {
        public bool Enabled { get; set; } = true;
        public bool IsPrimary { get; set; } = false;

        public bool InAction { get; set; } = false;

        public Weapon Data { get; set; }

        public float ReloadDelayTimer { get; set; } = 0;

        public int ProjectileCount { get; set; } = 0;

        public int BurstCount { get; set; } = 0;

        // Needed to know when we have ProjectileCount the direction of the next projectiles.
        // In order to be the same
        public Vector2 ProjectileDirection { get; set; }

        // Needed for StraightLineAlternative, when the projectile alternate direction
        public Facing? LastProjectileFacing { get; set; }

        public Vector2 BurstProjectileDirection { get; set; } = Vector2.Zero;

        public float ProjectileDelayTimer { get; set; } = 0;

        public float BurstDelayTimer { get; set; } = 0;

        // Clone
        public WeaponComponent Clone()
        {
            return (WeaponComponent)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
