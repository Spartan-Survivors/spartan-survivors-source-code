using BathrobeCore.ECS;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Collisions
{
    public class EnemyPlayerEndCollisionEvent : CollisionEvent
    {
        public EnemyPlayerEndCollisionEvent(World world, int playerId)
            : base(world, playerId)
        {
        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            CollisionEventData? Player;
            if (entityA.Id == _playerId)
                Player = entityA;
            else if (entityB.Id == _playerId)
                Player = entityB;
            else
                return false;

            CollisionEventData? Enemy;
            if (entityA.Entity.Has<EnemyComponent>())
                Enemy = entityA;
            else if (entityB.Entity.Has<EnemyComponent>())
                Enemy = entityB;
            else
                return false;

            if (Player != null && Enemy != null && Player.Value.Fixture.IsSensor == false)
            {
                Enemy.Value.Entity.Get<EnemyComponent>().DoDamage = false;
                return true;
            }

            return false;
        }
    }
}
