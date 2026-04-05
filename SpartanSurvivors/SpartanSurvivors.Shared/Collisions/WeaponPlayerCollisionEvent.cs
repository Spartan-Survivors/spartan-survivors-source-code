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
    public class WeaponPlayerCollisionEvent : CollisionEvent
    {
        private EntityFactory _entityFactory;
        private Dispatcher _dispatcher;

        public WeaponPlayerCollisionEvent(World world, EntityFactory entityFactory, int playerId, Dispatcher dispatcher)
            : base(world, playerId)
        {
            _entityFactory = entityFactory;
            _dispatcher = dispatcher;
        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            CollisionEventData? Player;
            if (entityA.Entity.Has<PlayerComponent>())
                Player = entityA;
            else if (entityB.Entity.Has<PlayerComponent>())
                Player = entityB;
            else
                return false;

            CollisionEventData? Weapon;
            if (entityA.Entity.Has<WeaponAreaComponent>() || entityA.Entity.Has<WeaponProjectileComponent>())
                Weapon = entityA;
            else if (entityB.Entity.Has<WeaponAreaComponent>() || entityB.Entity.Has<WeaponProjectileComponent>())
                Weapon = entityB;
            else
                return false;

            if (Player != null && Weapon != null)
            {
                (bool item1, WeaponIntermediateData data) = WeaponHelper.CalculateIntermediate(Player.Value.Entity, Weapon.Value.Entity, _entityFactory, _dispatcher);
                if (!item1) return false;

                if (data.impact)
                {
                    var weaponPosition = Weapon.Value.Entity.Get<Transform2>().Position;
                    _dispatcher.Invoke(() =>
                    {
                        var newEntity = _entityFactory.GetWorld().CreateEntity();
                        _ = Task.Run(() => _entityFactory.CreateEffect(newEntity, ResourceManager.IMPACT_EFFECT, weaponPosition, Color.White));
                    });
                }

                if (data.damageOnCollision == false)
                    return true;

                if (Player.Value.Entity.Has<ShieldComponent>())
                {
                    var enemyHealthComponent = Player.Value.Entity.Get<ShieldComponent>();
                    enemyHealthComponent.TakeDamageByWeaponId = data.weaponId;
                    enemyHealthComponent.AddDamage(data.damage);

                    if (enemyHealthComponent.IsAlive)
                    {
                        if (data.knockbackDirection != Vector2.Zero)
                        {
                            if (data.knockback > 0 && Player.Value.Entity.Has<Body>())
                            {
                                var senderEntityBody = Player.Value.Entity.Get<Body>();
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
