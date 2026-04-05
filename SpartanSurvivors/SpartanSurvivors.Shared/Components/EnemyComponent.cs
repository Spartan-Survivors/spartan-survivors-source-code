using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components.EnemyData;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Components.EnemyData
{
    public enum State : sbyte
    {
        Default,
        Death,
    }
}

namespace SpartanSurvivors.Shared.Components
{
    public class EnemyComponent
    {
        public string StringId { get; set; }

        public string Name { get; set; }

        public static float TakeDamageDuration;
        public static float TakeDamageDeathDuration;
        public static int TakeDamageColorR = 255;
        public static int TakeDamageColorG = 0;
        public static int TakeDamageColorB = 0;

        public bool DoDamage { get; set; } = false;
        public double DoDamageCooldownDuration { get; set; } = 1000;
        public double DoDamageCooldown { get; set; } = 0;

        public Facing Facing { get; set; } = Facing.Right;

        public State State { get; set; } = State.Default;
        public double StateTransitionDelay = 0;

        public Vector2 Orientation { get; set; }

        public float Speed = 30;
        public float Damage { get; set; } = 1;

        public int Score { get; set; } = 0;

        public int XP { get; set; } = 0;
        public int XPSpawnPercentage { get; set; } = 0;

        public int KnockbackResistance { get; set; } = 0;

        public int BloodColorR { get; set; } = 255;

        public int BloodColorG { get; set; } = 0;

        public int BloodColorB { get; set; } = 0;

        public string? BloodSplashSprite { get; set; } = null;

        public bool SpawnUnitsOnDeath { get; set; } = false;

        public string? SpawnUnitsOnDeathUnitId { get; set; } = null;

        public int SpawnUnitsOnDeathAmount { get; set; } = 0;

        public SpawnUnitsOnDeathAnimEnum SpawnUnitsOnDeathAnim { get; set; } = SpawnUnitsOnDeathAnimEnum.None;
    }
}
