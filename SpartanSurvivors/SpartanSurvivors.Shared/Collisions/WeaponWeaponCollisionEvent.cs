using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using System.Threading.Tasks;
using World = BathrobeCore.ECS.World;

namespace SpartanSurvivors.Shared.Collisions
{
    class WeaponWeaponCollisionEvent : CollisionEvent
    {
        private EntityFactory _entityFactory;
        private Dispatcher _dispatcher;

        public WeaponWeaponCollisionEvent(World world, EntityFactory entityFactory, int playerId, Dispatcher dispatcher)
            : base(world, playerId)
        {
            _entityFactory = entityFactory;
            _dispatcher = dispatcher;
        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            CollisionEventData? WeaponA = null;
            CollisionEventData? WeaponB = null;

            // Identify both weapons (projectile or area)
            if (entityA.Entity.Has<WeaponProjectileComponent>() || entityA.Entity.Has<WeaponAreaComponent>())
                WeaponA = entityA;

            if (entityB.Entity.Has<WeaponProjectileComponent>() || entityB.Entity.Has<WeaponAreaComponent>())
            {
                if (WeaponA == null)
                    WeaponA = entityB;  // Assign first weapon
                else
                    WeaponB = entityB;  // Assign second weapon
            }

            if (WeaponA == null || WeaponB == null)
                return false; // Ensure we have two valid weapons

            // Extract WeaponProjectileComponent or WeaponAreaComponent (whichever exists)
            var compA = WeaponA.Value.Entity.Has<WeaponProjectileComponent>()
                        ? (object)WeaponA.Value.Entity.Get<WeaponProjectileComponent>()
                        : WeaponA.Value.Entity.Has<WeaponAreaComponent>()
                            ? (object)WeaponA.Value.Entity.Get<WeaponAreaComponent>()
                            : null;

            var compB = WeaponB.Value.Entity.Has<WeaponProjectileComponent>()
                        ? (object)WeaponB.Value.Entity.Get<WeaponProjectileComponent>()
                        : WeaponB.Value.Entity.Has<WeaponAreaComponent>()
                            ? (object)WeaponB.Value.Entity.Get<WeaponAreaComponent>()
                            : null;

            // Ensure both components are valid
            if (compA == null || compB == null)
                return false;

            // Extract properties safely
            bool destroyOtherA = compA is WeaponProjectileComponent projA ? projA.DestroyOtherProjectiles : (compA is WeaponAreaComponent areaA && areaA.DestroyOtherProjectiles);
            bool destroyOtherB = compB is WeaponProjectileComponent projB ? projB.DestroyOtherProjectiles : (compB is WeaponAreaComponent areaB && areaB.DestroyOtherProjectiles);

            bool firedByEnemyA = compA is WeaponProjectileComponent projA2 ? projA2.FiredByEnemy : false;
            bool firedByEnemyB = compB is WeaponProjectileComponent projB2 ? projB2.FiredByEnemy : false;

            // If one has DestroyOtherProjectiles = true and FiredByEnemy differs, destroy the other
            if (destroyOtherA && firedByEnemyA != firedByEnemyB)
            {
                var weaponPosition = (entityA.Fixture.Body.GetTransform().p + point) * Config.PHYSICS_ENGINE_SCALE;
                _dispatcher.Invoke(() =>
                {
                    var newEntity = _entityFactory.GetWorld().CreateEntity();
                    _ = Task.Run(() => _entityFactory.CreateEffect(newEntity, ResourceManager.IMPACT_EFFECT, weaponPosition, Color.White));
                });

                _dispatcher.Invoke(() =>
                {
                    _world.DestroyEntity(WeaponB.Value.Id);
                });
            }
            else if (destroyOtherB && firedByEnemyA != firedByEnemyB)
            {
                var weaponPosition = (entityA.Fixture.Body.GetTransform().p + point) * Config.PHYSICS_ENGINE_SCALE;
                _dispatcher.Invoke(() =>
                {
                    var newEntity = _entityFactory.GetWorld().CreateEntity();
                    _ = Task.Run(() => _entityFactory.CreateEffect(newEntity, ResourceManager.IMPACT_EFFECT, weaponPosition, Color.White));
                });

                _dispatcher.Invoke(() =>
                {
                    _world.DestroyEntity(WeaponA.Value.Id);
                });
            }

            return false;
        }

    }
}
