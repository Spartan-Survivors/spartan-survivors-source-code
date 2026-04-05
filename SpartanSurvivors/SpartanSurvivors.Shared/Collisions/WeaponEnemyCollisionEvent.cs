using BathrobeCore;
using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using System.Threading.Tasks;
using World = BathrobeCore.ECS.World;

namespace SpartanSurvivors.Shared.Collisions
{
    public class WeaponEnemyCollisionEvent : CollisionEvent
    {
        private EntityFactory _entityFactory;
        private Dispatcher _dispatcher;

        public WeaponEnemyCollisionEvent(World world, EntityFactory entityFactory, int playerId, Dispatcher dispatcher)
            : base(world, playerId)
        {
            _entityFactory = entityFactory;
            _dispatcher = dispatcher;
        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            CollisionEventData? Enemy;
            if (entityA.Entity.Has<EnemyComponent>())
                Enemy = entityA;
            else if (entityB.Entity.Has<EnemyComponent>())
                Enemy = entityB;
            else
                return false;

            CollisionEventData? Weapon;
            if (entityA.Entity.Has<WeaponAreaComponent>() || entityA.Entity.Has<WeaponProjectileComponent>())
                Weapon = entityA;
            else if (entityB.Entity.Has<WeaponAreaComponent>() || entityB.Entity.Has<WeaponProjectileComponent>())
                Weapon = entityB;
            else
                return false;

            if (Enemy != null && Weapon != null)
            {
                if (Enemy.Value.Entity.Get<EnemyComponent>().State == Components.EnemyData.State.Death)
                    return false;

                (bool item1, WeaponIntermediateData data) = WeaponHelper.CalculateIntermediate(Enemy.Value.Entity, Weapon.Value.Entity, _entityFactory, _dispatcher);
                if (!item1) return false;

                if (data.impact)
                {
                    var weaponPosition = (entityA.Fixture.Body.GetTransform().p + point) * Config.PHYSICS_ENGINE_SCALE;
                    _dispatcher.Invoke(() =>
                    {
                        var newEntity = _entityFactory.GetWorld().CreateEntity();
                        _ = Task.Run(() => _entityFactory.CreateEffect(newEntity, ResourceManager.IMPACT_EFFECT, weaponPosition, Color.White));
                    });
                }

                if (data.damageOnCollision == false)
                    return true;

                if (Enemy.Value.Entity.Has<HealthComponent>())
                {
                    var enemyHealthComponent = Enemy.Value.Entity.Get<HealthComponent>();
                    enemyHealthComponent.TakeDamageByWeaponId = data.weaponId;
                    enemyHealthComponent.AddDamage(data.damage);

                    if (enemyHealthComponent.IsAlive)
                    {
                        var enemyComponent = Enemy.Value.Entity.Get<EnemyComponent>();

                        if (data.knockbackDirection != Vector2.Zero)
                        {
                            data.knockback -= (enemyComponent.KnockbackResistance
                                + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveKnockbackResistancePercentage, enemyComponent.KnockbackResistance));
                            if (data.knockback > 0 && Enemy.Value.Entity.Has<Body>())
                            {
                                var senderEntityBody = Enemy.Value.Entity.Get<Body>();
                                senderEntityBody.LinearVelocity = Vector2.Zero;
                                senderEntityBody.ApplyLinearImpulse(data.knockback * data.knockbackDirection);
                            }
                        }
                    }
                }

                return true;
            }
            return false;
        }
    }
}
