namespace SpartanSurvivors.Shared.Components
{
    public class WeaponProjectileComponent
    {
        public string Id { get; set; }

        public int Damage { get; set; }

        public bool DamageOnCollision { get; set; }

        public float LifespanTimer { get; set; } = 0;

        public float Knockback { get; set; }

        public int MaxPierce { get; set; }

        public int Pierce { get; set; } = 0;

        public bool Explosion { get; set; } = false;

        public float ExplosionHitboxX { get; set; }

        public float ExplosionHitboxY { get; set; }

        public string ExplosionSprite { get; set; }

        public string ExplosionSound { get; set; }

        public bool IsHitSpriteDisable { get; set; } = false;

        public bool ExplosionOnPiercing { get; set; } = false;
        public float ExplosionOnPiercingTimer { get; set; } = 0.0f;
        public float ExplosionOnPiercingDelay { get; set; } = 0.0f;

        public bool FiredByEnemy { get; set; } = false;

        public bool HideExplosionCrater { get; set; } = false;

        public bool DestroyOtherProjectiles { get; set; } = false;
    }
}
