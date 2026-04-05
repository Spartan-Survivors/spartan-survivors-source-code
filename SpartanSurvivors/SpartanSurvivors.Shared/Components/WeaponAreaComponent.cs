using BathrobeCore.ECS;

namespace SpartanSurvivors.Shared.Components
{
    public class WeaponAreaComponent
    {
        public string Id { get; set; }

        public Entity Emitter { get; set; }

        public int Damage { get; set; }

        public float Lifespan { get; set; }

        public float LifespanTimer { get; set; } = 0;

        public bool IndependentSpriteLifespan { get; set; } = false;

        public float Knockback { get; set; }

        public bool OrientedFromEntityDirection { get; set; } = false;

        public bool IsHitSpriteDisable { get; set; } = false;

        public bool FollowEntityPosition { get; set; } = false;

        public float OffsetX { get; set; }

        public float OffsetY { get; set; }

        public bool DestroyOtherProjectiles { get; set; } = false;
    }
}
