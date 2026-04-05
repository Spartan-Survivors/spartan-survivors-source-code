using BathrobeCore.ECS;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.XPOrbData;

namespace SpartanSurvivors.Shared.Collisions
{
    public class XPOrbCollisionEvent : CollisionEvent
    {
        public XPOrbCollisionEvent(World world, int playerId)
            : base(world, playerId)
        {

        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            CollisionEventData playerEntityData = entityA.Id == _playerId ? entityA : entityB.Id == _playerId ? entityB : default;
            if (playerEntityData.Id != _playerId) return false;

            CollisionEventData xpOrbEntityData;
            if (entityA.Entity.Has<XPOrbComponent>())
                xpOrbEntityData = entityA;
            else if (entityB.Entity.Has<XPOrbComponent>())
                xpOrbEntityData = entityB;
            else
                return false;

            var xpOrb = xpOrbEntityData.Entity.Get<XPOrbComponent>();
            if (playerEntityData.Fixture.IsSensor && xpOrb.State != State.Death)
            {
                xpOrb.State = State.Death;
                return true;
            }

            return false;
        }
    }
}
