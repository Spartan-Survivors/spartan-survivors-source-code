using BathrobeCore.ECS;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;
using World = BathrobeCore.ECS.World;

namespace SpartanSurvivors.Shared.Collisions
{
    public struct CollisionEventData
    {
        public int Id;
        public Entity Entity;
        public Fixture Fixture;
    }

    public abstract class CollisionEvent
    {
        protected World _world;
        protected int _playerId;

        public CollisionEvent(World world, int playerId)
        {
            _world = world;
            _playerId = playerId;
        }

        public bool ConsumeEvent(Contact contact)
        {
            Fixture fixtureA = contact.FixtureA;
            Fixture fixtureB = contact.FixtureB;

            if (fixtureA == null || fixtureB == null
                || fixtureA.Tag == null || fixtureB.Tag == null)
                return false;

            var fixtureAEntityId = (int)fixtureA.Tag;
            var fixtureAEntity = _world.GetEntity(fixtureAEntityId);

            var fixtureBEntityId = (int)fixtureB.Tag;
            var fixtureBEntity = _world.GetEntity(fixtureBEntityId);

            if (fixtureAEntity == null || fixtureBEntity == null)
                return false;

            return InternalEvent(new CollisionEventData
            {
                Id = fixtureAEntityId,
                Entity = fixtureAEntity,
                Fixture = fixtureA,
            },
            new CollisionEventData
            {
                Id = fixtureBEntityId,
                Entity = fixtureBEntity,
                Fixture = fixtureB,
            },
            contact.Manifold.Points[0].LocalPoint);
        }

        protected abstract bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point);
    }
}
