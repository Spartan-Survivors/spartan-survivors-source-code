using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using System;

namespace SpartanSurvivors.Shared.Systems
{
    public class WeaponAreaProjectileSystem : EntityProcessingSystem
    {
        private ComponentMapper<Body> _bodyMapper;
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<WeaponProjectileComponent> _weaponProjectileMapper;
        private ComponentMapper<WeaponAreaComponent> _weaponAreaMapper;

        private EntityFactory _entityFactory;

        public WeaponAreaProjectileSystem()
            : base(Aspect.One(typeof(WeaponProjectileComponent), typeof(WeaponAreaComponent)))
        {
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _bodyMapper = mapperService.GetMapper<Body>();
            _transformMapper = mapperService.GetMapper<Transform2>();
            _weaponProjectileMapper = mapperService.GetMapper<WeaponProjectileComponent>();
            _weaponAreaMapper = mapperService.GetMapper<WeaponAreaComponent>();
        }

        // Manage WeaponProjectileComponent.
        public override void Process(GameTime gameTime, int entityId)
        {
            if (_weaponProjectileMapper.Has(entityId))
                UpdateWeapon(gameTime, entityId, _weaponProjectileMapper.Get(entityId));
            else if (_weaponAreaMapper.Has(entityId))
                UpdateWeapon(gameTime, entityId, _weaponAreaMapper.Get(entityId));
        }

        private void UpdateWeapon(GameTime gameTime, int entityId, WeaponProjectileComponent weapon)
        {
            if (weapon.Pierce >= weapon.MaxPierce)
            {
                if (weapon.Explosion)
                {
                    var position = GetEntity(entityId).Get<Transform2>();
                    _entityFactory.CreateExplosion(weapon.Id, weapon.ExplosionSprite, weapon.ExplosionSound, position.Position, weapon.ExplosionHitboxX,
                        weapon.ExplosionHitboxY, weapon.Damage, weapon.Knockback, 50, weapon.FiredByEnemy, !weapon.HideExplosionCrater);
                }

                DestroyEntity(entityId);
            }
            else
            {
                if (weapon.ExplosionOnPiercing)
                    weapon.ExplosionOnPiercingTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            }
        }

        private void UpdateWeapon(GameTime gameTime, int entityId, WeaponAreaComponent weapon)
        {
            if (weapon.FollowEntityPosition)
            {
                if (_transformMapper.TryGet(weapon.Emitter.Id, out var emitterPosition))
                {
                    var emitterEntity = GetEntity(weapon.Emitter.Id);
                    var entity = GetEntity(entityId);
                    var body = entity.Get<Body>();

                    if (body != null)
                    {
                        Vector2 orientation = Vector2.Zero;
                        if (emitterEntity.Has<PlayerComponent>())
                        {
                            var player = emitterEntity.Get<PlayerComponent>();
                            if (player.IsMeleeSwinging)
                            {
                                orientation = new Vector2(
                                    (float)Math.Cos(player.MeleeSwingBaseRotation),
                                    (float)Math.Sin(player.MeleeSwingBaseRotation)
                                );
                            }
                            else
                                orientation = player.Orientation;
                        }
                        else if (emitterEntity.Has<EnemyComponent>())
                        {
                            orientation = emitterEntity.Get<EnemyComponent>().Orientation;
                        }

                        var rotationAngle = Math.Atan2((double)orientation.Y, (double)orientation.X);

                        // Normalize rotationAngle to [0, 2π)
                        rotationAngle = (float)(rotationAngle % (2 * Math.PI));
                        if (rotationAngle < 0)
                            rotationAngle += 2 * (float)Math.PI;

                        var position = emitterPosition.Position;
                        bool isFacingLeft = orientation.X < 0;
                        var combinedPosition = new Vector2(
                            weapon.OffsetX * Config.PHYSICS_ENGINE_SCALE,
                            (isFacingLeft ? -weapon.OffsetY : weapon.OffsetY) * Config.PHYSICS_ENGINE_SCALE
                        );

                        float cos = (float)Math.Cos(rotationAngle);
                        float sin = (float)Math.Sin(rotationAngle);
                        Vector2 rotatedPosition = new Vector2(
                            cos * combinedPosition.X - sin * combinedPosition.Y,
                            sin * combinedPosition.X + cos * combinedPosition.Y
                        );

                        body.Position = (position + rotatedPosition) / Config.PHYSICS_ENGINE_SCALE;
                        body.Rotation = (float)rotationAngle;

                        // Update sprite rendering
                        if (entity.Has<AnimatedSprite>())
                        {
                            var sprite = entity.Get<AnimatedSprite>();
                            sprite.Effect = isFacingLeft ? SpriteEffects.FlipVertically : SpriteEffects.None;
                        }
                    }
                }
            }
        }


    }
}
