using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;
using SpartanSurvivors.Shared.Collisions;
using SpartanSurvivors.Shared.Screens;
using System;
using System.Collections.Generic;
using EntitesWorld = BathrobeCore.ECS.World;

namespace SpartanSurvivors.Shared.Helpers
{
    public class PhysicsSimulation
    {
        private readonly nkast.Aether.Physics2D.Dynamics.World _world;
        private List<CollisionEvent> _beginContactEvents;
        private List<CollisionEvent> _continuousContactEvents;
        private List<CollisionEvent> _endContactEvents;

        private EntityFactory _entityFactory;
        private Dispatcher _dispatcher;

        public PhysicsSimulation()
        {
            _world = new nkast.Aether.Physics2D.Dynamics.World();
            _world.Gravity = new Vector2(0, 90.81f);

            _world.ContactManager.VelocityConstraintsMultithreadThreshold = 64;
            _world.ContactManager.PositionConstraintsMultithreadThreshold = 64;
            _world.ContactManager.CollideMultithreadThreshold = 64;

            _world.ContactManager.BeginContact += BeginContactEventHandler;
            _world.ContactManager.EndContact += EndContactEventHandler;

            _dispatcher = new Dispatcher();
        }

        public void Initialize(InGameScreen inGameScreen, EntitesWorld entitiesWorld, int playerId)
        {
            _beginContactEvents = new List<CollisionEvent>
            {
                new EnemyPlayerCollisionEvent(entitiesWorld, playerId),
                new WeaponEnemyCollisionEvent(entitiesWorld, _entityFactory, playerId, _dispatcher),
                new XPOrbCollisionEvent(entitiesWorld, playerId),
                new DropCollisionEvent(entitiesWorld, inGameScreen, playerId, _dispatcher),
                new WeaponPlayerCollisionEvent(entitiesWorld, _entityFactory, playerId, _dispatcher),
                new WeaponWeaponCollisionEvent(entitiesWorld, _entityFactory, playerId, _dispatcher),
            };

            _endContactEvents = new List<CollisionEvent>
            {
                new EnemyPlayerEndCollisionEvent(entitiesWorld, playerId),
            };
        }

        public void Update(GameTime gameTime)
        {
            float timeStep = Math.Min((float)gameTime.ElapsedGameTime.TotalSeconds, (1f / 30f));
            _world.Step(timeStep);

            _dispatcher.WorkLoop();
        }

        private bool BeginContactEventHandler(Contact contact)
        {
            foreach (var item in _beginContactEvents)
            {
                if (item.ConsumeEvent(contact))
                    break;
            }

            return true;
        }

        private void EndContactEventHandler(Contact contact)
        {
            foreach (var item in _endContactEvents)
            {
                if (item.ConsumeEvent(contact))
                    break;
            }
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public nkast.Aether.Physics2D.Dynamics.World GetWorld()
        {
            return _world;
        }

        public void RemoveBodyInWorld(Body body)
        {
            _world.Remove(body);
        }
    }
}
