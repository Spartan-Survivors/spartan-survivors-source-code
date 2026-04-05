using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.WeaponData;
using SpartanSurvivors.Shared.Structs;
using System;

namespace SpartanSurvivors.Shared.Helpers
{
    public struct WeaponIntermediateData
    {
        public float knockback { get; set; }
        public Vector2 knockbackDirection { get; set; } = Vector2.Zero;
        public string weaponId { get; set; }
        public int damage { get; set; }
        public bool damageOnCollision { get; set; }
        public bool impact { get; set; } = false;

        public WeaponIntermediateData()
        { }
    };

    public class WeaponHelper
    {
        private static readonly Random RNG = new Random();

        public static (bool, WeaponIntermediateData) CalculateIntermediate(Entity enemyEntity, Entity weaponEntity, EntityFactory entityFactory, Dispatcher dispatcher)
        {
            WeaponIntermediateData res = new WeaponIntermediateData();

            if (weaponEntity.Has<WeaponAreaComponent>())
            {
                // WeaponAreaComponent
                var weaponComponent = weaponEntity.Get<WeaponAreaComponent>();
                res.knockback = weaponComponent.Knockback;

                res.impact = !weaponComponent.IsHitSpriteDisable;

                // Get knockback direction
                if (res.knockback > 0 && enemyEntity.Has<Body>())
                {
                    if (weaponComponent.OrientedFromEntityDirection)
                    {
                        Facing facing = Facing.Right;
                        if (weaponComponent.Emitter != null)
                        {
                            if (weaponComponent.Emitter.Has<PlayerComponent>())
                                facing = weaponComponent.Emitter.Get<PlayerComponent>().Facing;
                            else if (weaponComponent.Emitter.Has<EnemyComponent>())
                                facing = weaponComponent.Emitter.Get<EnemyComponent>().Facing;
                        }

                        res.knockbackDirection = facing == Facing.Right ? new Vector2(1, 0) : new Vector2(-1, 0);
                    }
                    else
                    {
                        var entityPos = enemyEntity.Get<Body>().Position * Config.PHYSICS_ENGINE_SCALE;
                        Vector2 areaPos = Vector2.Zero;

                        if (weaponEntity.Has<Body>())
                            areaPos = weaponEntity.Get<Body>().Position * Config.PHYSICS_ENGINE_SCALE;

                        Vector2 direction = entityPos - areaPos;
                        direction.Normalize();
                        res.knockbackDirection = direction;
                    }
                }

                res.weaponId = weaponComponent.Id;
                res.damage = weaponComponent.Damage;
                res.damageOnCollision = true;
            }
            else
            {
                // WeaponProjectileComponent
                var weaponComponent = weaponEntity.Get<WeaponProjectileComponent>();

                if (weaponComponent.Pierce >= weaponComponent.MaxPierce)
                    return (true, new WeaponIntermediateData());

                weaponComponent.Pierce += 1;
                res.knockback = weaponComponent.Knockback;
                res.impact = !weaponComponent.IsHitSpriteDisable;

                if (res.knockback > 0 && enemyEntity.Has<Body>())
                {
                    var velocityDirection = Vector2.Zero;
                    if (weaponEntity.Has<Body>())
                        velocityDirection = weaponEntity.Get<Body>().LinearVelocity;

                    if (velocityDirection == Vector2.Zero)
                        velocityDirection = enemyEntity.Get<Body>().LinearVelocity * -1;

                    if (velocityDirection != Vector2.Zero)
                    {
                        velocityDirection.Normalize();
                        res.knockbackDirection = velocityDirection;
                    }
                }

                // Don't explode for the last piercing because it is handled in WeaponAreaProjectileSystem
                if (weaponComponent.Explosion && weaponComponent.ExplosionOnPiercing
                    && weaponComponent.ExplosionOnPiercingTimer >= weaponComponent.ExplosionOnPiercingDelay
                    && weaponComponent.Pierce < weaponComponent.MaxPierce)
                {
                    var position = weaponEntity.Get<Body>().Position * Config.PHYSICS_ENGINE_SCALE;
                    dispatcher.Invoke(() =>
                    {
                        weaponComponent.ExplosionOnPiercingTimer = 0.0f;
                        entityFactory.CreateExplosion(weaponComponent.Id, weaponComponent.ExplosionSprite, weaponComponent.ExplosionSound, position, weaponComponent.ExplosionHitboxX,
                            weaponComponent.ExplosionHitboxY, weaponComponent.Damage, weaponComponent.Knockback, 50, weaponComponent.FiredByEnemy, !weaponComponent.HideExplosionCrater);
                    });
                }

                res.weaponId = weaponComponent.Id;
                res.damage = weaponComponent.Damage;
                res.damageOnCollision = weaponComponent.DamageOnCollision;
            }

            return (true, res);
        }

        public static float CalculateSpread(WeaponComponent weaponComponent, float parentDirectionX, int projectileNumber)
        {
            var spreadAngle = 0.0f;
            if (weaponComponent.Data.Spread > 0)
            {
                if (weaponComponent.Data.SpreadDistribution == (int)SpreadDistribution.Random)
                {
                    // Random
                    float radAngle = weaponComponent.Data.SpreadRad;
                    spreadAngle = (float)RNG.NextDouble() * 2 * radAngle - radAngle;
                }
                else
                {
                    // Equal distribution
                    float angle = weaponComponent.Data.SpreadRad;
                    int numberOfProjectiles = weaponComponent.Data.NumberOfProjectile;

                    // Calculate the angle for the current projectile
                    float currentAngle = 0.0f;
                    if (weaponComponent.Data.SpreadDistributionPosition == (int)SpreadDistributionPosition.Top)
                    {
                        if (weaponComponent.Data.SpreadBehavior2)
                        {
                            float angleIncrement = angle / numberOfProjectiles;
                            currentAngle = angleIncrement * projectileNumber;
                        }
                        else
                        {
                            float angleIncrement = angle / (numberOfProjectiles - 1);
                            currentAngle = (-angle / 2) + (angleIncrement * projectileNumber);
                        }
                    }
                    else if (weaponComponent.Data.SpreadDistributionPosition == (int)SpreadDistributionPosition.Middle)
                    {
                        if (weaponComponent.Data.SpreadBehavior2)
                        {
                            var fakeProjectileNumber = projectileNumber + (projectileNumber % 2 == 1 ? 1 : 0);
                            if (projectileNumber == 0) fakeProjectileNumber = 0;
                            if (projectileNumber == 2) fakeProjectileNumber = 1;
                            if (fakeProjectileNumber >= weaponComponent.Data.NumberOfProjectile) fakeProjectileNumber = weaponComponent.Data.NumberOfProjectile - 1;

                            float angleIncrement = angle / numberOfProjectiles;
                            currentAngle = angleIncrement * fakeProjectileNumber;
                        }
                        else
                        {
                            var numOfProj = numberOfProjectiles % 2 == 1 ? numberOfProjectiles - 1 : numberOfProjectiles;
                            var projNum = numberOfProjectiles % 2 == 1 ? projectileNumber - 1 : projectileNumber;

                            float angleIncrement = (angle / 2) / (numOfProj / 2);

                            // First one at the middle
                            if (projectileNumber == 0 && numberOfProjectiles % 2 == 1)
                                currentAngle = 0.0f;
                            else
                            {
                                var tempProjectileNumber = projNum == 0 ? 0 : projNum / 2;
                                if (projNum % 2 == 0)
                                    currentAngle = -angleIncrement * (tempProjectileNumber + 1);
                                else
                                    currentAngle = angleIncrement * (tempProjectileNumber + 1);
                            }
                        }
                    }
                    else
                    {
                        if (weaponComponent.Data.SpreadBehavior2)
                        {
                            float angleIncrement = angle / numberOfProjectiles;
                            currentAngle = -angleIncrement * projectileNumber;
                        }
                        else
                        {
                            float angleIncrement = angle / (numberOfProjectiles - 1);
                            currentAngle = (angle / 2) + (-angleIncrement * projectileNumber);
                        }
                    }

                    if (parentDirectionX < 0)
                        currentAngle *= -1;

                    spreadAngle = currentAngle;
                }
            }
            return spreadAngle;
        }

        public static Vector2 CalculateProjectileDirection(EntityFactory entityFactory, WeaponComponent weaponComponent, Vector2 position, Facing facing, Vector2 parentDirection, bool firedByEnemy = false)
        {
            float projectileDirX = 0;
            float projectileDirY = 0;

            if (firedByEnemy == true)
            {
                if (weaponComponent.Data.ProjectileBehaviorType == (int)WeaponProjectileBehavior.Closest
                    || weaponComponent.Data.ProjectileBehaviorType == (int)WeaponProjectileBehavior.RandomOpponent)
                    weaponComponent.Data.ProjectileBehaviorType = (int)WeaponProjectileBehavior.StraightLine;
            }

            if (weaponComponent.Data.ProjectileTrajectoryType == (int)WeaponProjectileTrajectoryType.Curve)
            {
                switch (weaponComponent.Data.ProjectileBehaviorType)
                {
                    case (int)WeaponProjectileBehavior.StraightLine:
                        {
                            var orientation = (facing == Facing.Right ? 1 : -1);

                            projectileDirX = weaponComponent.Data.ProjectileCurveAngleX * orientation;
                            projectileDirY = weaponComponent.Data.ProjectileCurveAngleY;
                            break;
                        }
                    case (int)WeaponProjectileBehavior.StraightLineAlternative:
                        {
                            if (weaponComponent.LastProjectileFacing == null)
                                weaponComponent.LastProjectileFacing = facing;
                            else
                                weaponComponent.LastProjectileFacing = (weaponComponent.LastProjectileFacing == Facing.Left ? Facing.Right : Facing.Left);

                            var orientation = (weaponComponent.LastProjectileFacing == Facing.Right ? 1 : -1);
                            projectileDirX = weaponComponent.Data.ProjectileCurveAngleX * orientation;
                            projectileDirY = weaponComponent.Data.ProjectileCurveAngleY;
                            break;
                        }
                }
            }
            else
            {
                if (weaponComponent.Data.ProjectileType == (int)WeaponProjectionType.Burst
                    && weaponComponent.BurstProjectileDirection != Vector2.Zero)
                {
                    projectileDirX = weaponComponent.BurstProjectileDirection.X;
                    projectileDirY = weaponComponent.BurstProjectileDirection.Y;
                }
                else
                {
                    switch (weaponComponent.Data.ProjectileBehaviorType)
                    {
                        case (int)WeaponProjectileBehavior.RandomDirection:
                            projectileDirX = RNG.NextAngle();
                            projectileDirY = RNG.NextAngle();

                            weaponComponent.BurstProjectileDirection = new Vector2(projectileDirX, projectileDirY);
                            break;
                        case (int)WeaponProjectileBehavior.StraightLine:
                            if (parentDirection.X == 0 && parentDirection.Y == 0)
                            {
                                projectileDirX = (facing == Facing.Right ? 1.0f : -1.0f);
                                projectileDirY = 0.0f;
                            }
                            else
                            {
                                projectileDirX = parentDirection.X;
                                projectileDirY = parentDirection.Y;
                            }
                            weaponComponent.BurstProjectileDirection = new Vector2(projectileDirX, projectileDirY);
                            break;
                        case (int)WeaponProjectileBehavior.RandomOpponent:
                            var ennemies = entityFactory.GetEnemySystem().ActiveEntities;

                            int randomIndex = RNG.Next(ennemies.Count);
                            int randomEntityID = ennemies[randomIndex];

                            var tempEntity = entityFactory.GetWorld().GetEntity(randomEntityID);
                            if (tempEntity != null && tempEntity.Has<Transform2>())
                            {
                                var transform = tempEntity.Get<Transform2>();
                                projectileDirX = transform.Position.X - position.X;
                                projectileDirY = transform.Position.Y - position.Y;
                            }
                            else
                            {
                                projectileDirX = RNG.NextAngle();
                                projectileDirY = RNG.NextAngle();
                            }
                            weaponComponent.BurstProjectileDirection = new Vector2(projectileDirX, projectileDirY);
                            break;
                        case (int)WeaponProjectileBehavior.Closest:
                            var closestTransform = entityFactory.GetEnemySystem().GetClosestEntityToPlayerPosition();
                            if (closestTransform != Vector2.Zero)
                            {
                                projectileDirX = closestTransform.X - position.X;
                                projectileDirY = closestTransform.Y - position.Y;

                                weaponComponent.BurstProjectileDirection = new Vector2(projectileDirX, projectileDirY);
                            }
                            else
                                return weaponComponent.ProjectileDirection;
                            break;
                    }
                }
            }

            var res = new Vector2(projectileDirX, projectileDirY);
            weaponComponent.ProjectileDirection = res;
            return res;
        }
    }
}
