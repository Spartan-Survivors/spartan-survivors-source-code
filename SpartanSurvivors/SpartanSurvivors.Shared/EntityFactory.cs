using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.ECS;
using BathrobeCore.Helpers;
using BathrobeCore.Sprites;
using BathrobeCore.TextureAtlases;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Collision;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.WeaponData;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using SpartanSurvivors.Shared.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PhysicsWorld = nkast.Aether.Physics2D.Dynamics;
using World = BathrobeCore.ECS.World;

namespace SpartanSurvivors.Shared
{
    [Flags]
    public enum Category
    {
        None = PhysicsWorld.Category.None,
        Wall = PhysicsWorld.Category.Cat1,
        Enemy = PhysicsWorld.Category.Cat2,
        Weapon = PhysicsWorld.Category.Cat3,
        EnemyWeapon = PhysicsWorld.Category.Cat5,
        Player = PhysicsWorld.Category.Cat4,
    }

    public class EntityFactory
    {
        private static readonly Random RNG = new Random();

        private readonly World _world;
        private readonly EnemySystem _enemySystem;
        private readonly XPOrbSystem _xpOrbSystem;
        private readonly PhysicsSimulation _physicsSimulation;
        private readonly ContentManager _contentManager;
        private readonly GraphicsDevice _graphicsDevice;
        private readonly GameData _gameData;

        private Dispatcher _mainThreadDispatcher;

        private float _decalDuration;

        public EntityFactory(World world, EnemySystem enemySystem, XPOrbSystem xpOrbSystem,
            PhysicsSimulation physicsSimulation, ContentManager contentManager,
             GraphicsDevice graphicsDevice, GameData gameData)
        {
            _world = world;
            _enemySystem = enemySystem;
            _xpOrbSystem = xpOrbSystem;
            _physicsSimulation = physicsSimulation;
            _contentManager = contentManager;
            _graphicsDevice = graphicsDevice;
            _gameData = gameData;

            _mainThreadDispatcher = new Dispatcher();

            _decalDuration = Global.IsLowRamDevice ? ResourceManager.DECAL_DURATION_LOW_END : ResourceManager.DECAL_DURATION;
        }

        public Entity CreatePlayer(Vector2 position, Player data)
        {
            var entity = _world.CreateEntity();

            var body = _physicsSimulation.GetWorld().CreateBody(new Vector2(position.X / Config.PHYSICS_ENGINE_SCALE,
                position.Y / Config.PHYSICS_ENGINE_SCALE), 0, PhysicsWorld.BodyType.Dynamic);
            body.IgnoreGravity = true;
            body.Mass = data.Mass;
            body.LinearDamping = 15.0f;

            var fixture = body.CreateRectangle(data.HitboxX, data.HitboxY, 0.0f, Vector2.Zero);
            fixture.CollisionCategories = (PhysicsWorld.Category)Category.Player;
            fixture.Tag = entity.Id;

            var sensorFixture = body.CreateRectangle(data.HitboxSensorX, data.HitboxSensorY, 0.0f, Vector2.Zero);
            sensorFixture.Tag = entity.Id;
            sensorFixture.IsSensor = true;

            var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, data.Sprite);
            entity.Attach(animatedSprite);

            entity.Attach(new Transform2(position));
            entity.Attach(body);
            entity.Attach(new ShieldComponent { Points = data.Health, MaximumPoints = data.Health, ShieldPoints = data.Shield, MaximumShieldPoints = data.Shield });
            entity.Attach(new LevelComponent { Points = 0, MaximumPoints = (int)ResourceManager.XP_INITIAL_STEP });

            var weaponTexture = ResourceManager.GetInstance().LoadTexture2D(_contentManager, _graphicsDevice, data.WeaponSprite);
            entity.Attach(new PlayerComponent
            {
                DefaultSpeed = data.Speed,
                Speed = data.Speed,
                DefaultShieldRecuperation = (int)data.ShieldRecuperation,
                ShieldRecuperation = (int)data.ShieldRecuperation,
                DefaultShieldRecuperationSpeed = (int)data.ShieldRecuperationSpeed,
                ShieldRecuperationSpeed = (int)data.ShieldRecuperationSpeed,
                WeaponSpriteTexture2D = weaponTexture,
                HurtBloodSprite = data.HurtBloodSprite,
            });

            var audioManager = new AudioSourceEffectComponentManager();
            audioManager.Attach(new AudioSourceEffectComponent("hurt", data.HurtSound, _contentManager));
            audioManager.Attach(new AudioSourceEffectComponent("shield", data.ShieldHurtSound, _contentManager));
            entity.Attach(audioManager);

            var weaponComponentManager = new WeaponComponentManager();
            var selectedWeapon = _gameData.Weapons.First(x => x.StringId == data.Weapon);
            weaponComponentManager.Attach(new WeaponComponent { IsPrimary = true, Data = selectedWeapon });
            entity.Attach(weaponComponentManager);

            var perkComponentManager = new PerkComponentManager();
            var selectedPerk = _gameData.Perks.FirstOrDefault(x => x.StringId == data.Perk);
            if (selectedPerk != null)
                perkComponentManager.Attach(new PerkComponent { Enabled = true, Data = selectedPerk });
            entity.Attach(perkComponentManager);
            perkComponentManager.CalculateBonuses();

            return entity;
        }

        public void Update()
        {
            _mainThreadDispatcher.WorkLoop();
        }

        public Entity CreateEnemy(Vector2 position, Enemy data)
        {
            var entity = _world.CreateEntity();
            CreateEnemy(entity, position, data);
            return entity;
        }

        public Entity CreateEnemy(Entity entity, Vector2 position, Enemy data)
        {
            var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, data.Sprites[RNG.Next(data.Sprites.Count)], "walk");
            entity.Attach(animatedSprite);
            entity.Attach(new Transform2(position));

            var health = (int)(data.Health + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveHealthPercentage, data.Health));
            if (Global.GlobalEndlessPowerCyclePercentage > 0)
            {
                var newHealth = (int)(health + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, health));
                entity.Attach(new HealthComponent { Points = newHealth, MaximumPoints = newHealth });
            }
            else
                entity.Attach(new HealthComponent { Points = health, MaximumPoints = health });

            var body = _physicsSimulation.GetWorld().CreateBody(new Vector2(position.X / Config.PHYSICS_ENGINE_SCALE,
                    position.Y / Config.PHYSICS_ENGINE_SCALE), 0, PhysicsWorld.BodyType.Dynamic);
            body.IgnoreGravity = true;
            body.LinearDamping = 15.0f;
            var fixture = body.CreateRectangle(data.HitboxX, data.HitboxY, 0.0f, Vector2.Zero);
            fixture.Tag = entity.Id;
            fixture.CollisionCategories = (PhysicsWorld.Category)Category.Enemy;
            fixture.CollidesWith = (PhysicsWorld.Category)(Category.Wall | Category.Enemy | Category.Weapon | Category.Player);
            entity.Attach(body);

            var enemy = new EnemyComponent();
            enemy.StringId = data.StringId;
            enemy.Name = data.Name;
            enemy.Damage = data.Damage;
            enemy.DoDamageCooldownDuration = data.DamageCooldownDuration;
            enemy.DoDamageCooldown = data.DamageCooldownDuration;
            enemy.Speed = data.Speed;
            enemy.Score = data.Score;
            enemy.XP = data.XP;
            enemy.XPSpawnPercentage = data.XPSpawnPercentage;
            enemy.KnockbackResistance = data.KnockbackResistance;
            enemy.BloodColorR = data.BloodColorR;
            enemy.BloodColorG = data.BloodColorG;
            enemy.BloodColorB = data.BloodColorB;
            enemy.BloodSplashSprite = data.BloodSplashSprite;
            enemy.SpawnUnitsOnDeath = data.SpawnUnitsOnDeath;
            enemy.SpawnUnitsOnDeathUnitId = data.SpawnUnitsOnDeathUnitId;
            enemy.SpawnUnitsOnDeathAmount = data.SpawnUnitsOnDeathAmount;
            enemy.SpawnUnitsOnDeathAnim = (SpawnUnitsOnDeathAnimEnum)data.SpawnUnitsOnDeathAnim;

            if (Global.GlobalEndlessPowerCyclePercentage > 0)
            {
                enemy.Damage = data.Damage + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, enemy.Damage);
                enemy.Speed = data.Speed + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, enemy.Speed);
            }

            entity.Attach(enemy);

            if (data.EnableWeapon && data.EquippedWeaponsIds != null && data.EquippedWeaponsIds.Count > 0)
            {
                var weaponComponentManager = new WeaponComponentManager();

                data.EquippedWeaponsIds.ForEach(x =>
                {
                    var selectedWeapon = _gameData.Weapons.First(y => y.StringId == x);
                    weaponComponentManager.Attach(new WeaponComponent { Data = selectedWeapon });
                });

                entity.Attach(weaponComponentManager);
            }

            if (data.IsBoss)
                entity.Attach(new BossComponent { Offset = data.BossOffsetY });

            return entity;
        }

        public Entity CreateEnemyCurve(Vector2 position, Enemy data, Facing direction, float angleX, float angleY, float speed)
        {
            var entity = _world.CreateEntity();

            // Sprite
            var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, data.Sprites[RNG.Next(data.Sprites.Count)]);
            animatedSprite.Depth = (float)(RNG.NextDouble() * 0.1 + 0.1);
            entity.Attach(animatedSprite);

            // Curve
            var orientation = (direction == Facing.Right ? 1 : -1);
            float projectileDirX = angleX * orientation;
            float projectileDirY = angleY;

            if (projectileDirX < 0)
                animatedSprite.Effect = SpriteEffects.FlipHorizontally; // Flip direction.
            else
                animatedSprite.Effect = SpriteEffects.None; // Original direction.

            // Transform
            var originalPos = new Vector2(position.X, position.Y);
            position.Y -= 1.0f;
            entity.Attach(new Transform2(position));

            // Body
            var impulseProjectileDirection = new Vector2(projectileDirX, projectileDirY);
            impulseProjectileDirection.Normalize();

            // Body
            var world = _physicsSimulation.GetWorld();
            var body = world.CreateBody(position / Config.PHYSICS_ENGINE_SCALE, 0, BodyType.Dynamic);
            body.IgnoreGravity = false;
            body.IsBullet = true;

            body.ApplyLinearImpulse(impulseProjectileDirection * speed);
            entity.Attach(body);

            // Lifespan
            TriggerAtTargetPositionYComponent targetComponent = new TriggerAtTargetPositionYComponent(originalPos.Y);
            targetComponent.OnTargetPosition = () =>
            {
                _mainThreadDispatcher.Invoke(() =>
                {
                    entity.Detach<TriggerAtTargetPositionYComponent>();

                    // Add health
                    var health = (int)(data.Health + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveHealthPercentage, data.Health));
                    if (Global.GlobalEndlessPowerCyclePercentage > 0)
                    {
                        var newHealth = (int)(health + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, health));
                        entity.Attach(new HealthComponent { Points = newHealth, MaximumPoints = newHealth });
                    }
                    else
                        entity.Attach(new HealthComponent { Points = health, MaximumPoints = health });

                    // Body
                    var body = entity.Get<Body>();
                    body.IgnoreGravity = true;
                    body.IsBullet = false;
                    body.LinearDamping = 15.0f;

                    var fixture = body.CreateRectangle(data.HitboxX, data.HitboxY, 0.0f, Vector2.Zero);
                    fixture.Tag = entity.Id;
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.Enemy;
                    fixture.CollidesWith = (PhysicsWorld.Category)(Category.Wall | Category.Enemy | Category.Weapon | Category.Player);
                    entity.Attach(body);

                    // Anim
                    var sprite = entity.Get<AnimatedSprite>();
                    sprite.Depth = 0.0f;
                    sprite.Play("walk");
                });
            };
            entity.Attach(targetComponent);

            // Enemy
            var enemy = new EnemyComponent();
            enemy.StringId = data.StringId;
            enemy.Name = data.Name;
            enemy.Damage = data.Damage;
            enemy.DoDamageCooldownDuration = data.DamageCooldownDuration;
            enemy.DoDamageCooldown = data.DamageCooldownDuration;
            enemy.Speed = data.Speed;
            enemy.Score = data.Score;
            enemy.XP = data.XP;
            enemy.XPSpawnPercentage = data.XPSpawnPercentage;
            enemy.KnockbackResistance = data.KnockbackResistance;
            enemy.BloodColorR = data.BloodColorR;
            enemy.BloodColorG = data.BloodColorG;
            enemy.BloodColorB = data.BloodColorB;
            enemy.BloodSplashSprite = data.BloodSplashSprite;
            enemy.SpawnUnitsOnDeath = data.SpawnUnitsOnDeath;
            enemy.SpawnUnitsOnDeathUnitId = data.SpawnUnitsOnDeathUnitId;
            enemy.SpawnUnitsOnDeathAmount = data.SpawnUnitsOnDeathAmount;
            enemy.SpawnUnitsOnDeathAnim = (SpawnUnitsOnDeathAnimEnum)data.SpawnUnitsOnDeathAnim;

            if (Global.GlobalEndlessPowerCyclePercentage > 0)
            {
                enemy.Damage = data.Damage + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, enemy.Damage);
                enemy.Speed = data.Speed + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, enemy.Speed);
            }

            if (data.IsBoss)
                entity.Attach(new BossComponent { Offset = data.BossOffsetY });

            entity.Attach(enemy);
            return entity;
        }

        public Entity CreateWeaponProjectile(Vector2 position, Facing facing, Vector2 parentDirection, WeaponComponent weaponComponent,
            int projectileNumber = 0, Vector2? projectileDir = null, bool firedByEnemy = false, Perk? perkBonus = null)
        {
            var entity = _world.CreateEntity();
            CreateWeaponProjectile(entity, position, facing, parentDirection, weaponComponent, projectileNumber, projectileDir, firedByEnemy, perkBonus);
            return entity;
        }

        public Entity CreateWeaponProjectile(Entity entity, Vector2 position, Facing facing, Vector2 parentDirection, WeaponComponent weaponComponent,
            int projectileNumber = 0, Vector2? projectileDir = null, bool firedByEnemy = false, Perk? perkBonus = null)
        {
            AnimatedSprite animatedSprite = null;
            var effectSprite = weaponComponent.Data.EffectSprite;
            if (System.IO.Path.GetExtension(effectSprite) == ".png")
            {
                var texture = ResourceManager.GetInstance().LoadTexture2D(_contentManager, _graphicsDevice, effectSprite);

                Dictionary<string, Rectangle> regions = new Dictionary<string, Rectangle>
                {
                    { "anim", new Rectangle(0, 0, texture.Width, texture.Height) },
                };
                var textureAtlas = new TextureAtlas("effectSprite", texture, regions);

                var spriteSheet = new SpriteSheet();
                spriteSheet.TextureAtlas = textureAtlas;
                spriteSheet.Cycles.Add("anim", new SpriteSheetAnimationCycle());

                animatedSprite = new AnimatedSprite(spriteSheet);
            }
            else
            {
                animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, effectSprite, "anim");
            }

            if (weaponComponent.Data.IsOnTopOfEverything)
                animatedSprite.Depth = 0.3f;
            else
                animatedSprite.Depth = -0.1f;

            _mainThreadDispatcher.Invoke(() => entity.Attach(animatedSprite));

            if (projectileDir == null)
                projectileDir = WeaponHelper.CalculateProjectileDirection(this, weaponComponent, position, facing, parentDirection, firedByEnemy);

            float rotationAngle = (float)Math.Atan2((double)projectileDir?.Y, (double)projectileDir?.X);
            rotationAngle += WeaponHelper.CalculateSpread(weaponComponent, parentDirection.X, projectileNumber);

            if (projectileDir?.X < 0)
                animatedSprite.Effect = SpriteEffects.FlipVertically; // Flip direction.
            else
                animatedSprite.Effect = SpriteEffects.None; // Original direction.

            // Transform
            _mainThreadDispatcher.Invoke(() => entity.Attach(new Transform2(position, rotationAngle)));

            // Body
            weaponComponent.ProjectileDirection = MathExtended.ConvertRadianToVector(rotationAngle);

            _mainThreadDispatcher.Invoke(() =>
            {
                var body = _physicsSimulation.GetWorld().CreateBody(position / Config.PHYSICS_ENGINE_SCALE, rotationAngle, PhysicsWorld.BodyType.Dynamic);
                if (weaponComponent.Data.ProjectileTrajectoryType == (int)WeaponProjectileTrajectoryType.Curve)
                    body.IgnoreGravity = false;
                else
                    body.IgnoreGravity = true;

                if (weaponComponent.Data.Speed > 0)
                {
                    body.IsBullet = true;
                    var impulseProjectileDirection = weaponComponent.ProjectileDirection;

                    body.ApplyLinearImpulse(impulseProjectileDirection *
                        (weaponComponent.Data.Speed + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponSpeedPercentage, weaponComponent.Data.Speed)
                                                    + MathExtended.Percentage(perkBonus?.WeaponSpeedPercentage ?? 0, weaponComponent.Data.Speed)));
                }

                var fixture = body.CreateRectangle(weaponComponent.Data.HitboxX, weaponComponent.Data.HitboxY, 0.0f, Vector2.Zero);
                fixture.Tag = entity.Id;
                fixture.IsSensor = true;

                if (firedByEnemy)
                {
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.EnemyWeapon;
                    fixture.CollidesWith = (PhysicsWorld.Category)(Category.Weapon | Category.Player);
                }
                else
                {
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.Weapon;
                    fixture.CollidesWith = (PhysicsWorld.Category)(Category.EnemyWeapon | Category.Enemy);
                }
                entity.Attach(body);
            });

            // Audio
            if (weaponComponent.Data.IsAudioOncePerActivation == false && weaponComponent.Data.Sounds != null 
                && weaponComponent.Data.Sounds.Count > 0 && weaponComponent.Data.SoundOncePerBurst == false)
            {
                var soundEffect = ResourceManager.GetInstance().LoadSoundEffect(_contentManager, weaponComponent.Data.Sounds[RNG.Next(weaponComponent.Data.Sounds.Count)]);
                AudioMixer.GetInstance().Play(soundEffect, weaponComponent.IsPrimary ? ResourceManager.MIXER[(int)Mixer.WeaponMain] : ResourceManager.MIXER[(int)Mixer.WeaponAdditional]);
            }

            // Calculate bonuses
            var damage = weaponComponent.Data.Damage + (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponDamagePercentage, weaponComponent.Data.Damage)
                + (int)MathExtended.Percentage(perkBonus?.WeaponDamagePercentage ?? 0, weaponComponent.Data.Damage);
            var knockback = weaponComponent.Data.Knockback + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponKnockbackPercentage, weaponComponent.Data.Knockback)
                + (int)MathExtended.Percentage(perkBonus?.WeaponKnockbackPercentage ?? 0, weaponComponent.Data.Knockback);
            var ExplosionHitboxX = weaponComponent.Data.ExplosionHitboxX + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponAoEPercentage, weaponComponent.Data.ExplosionHitboxX)
                + (int)MathExtended.Percentage(perkBonus?.WeaponAoEPercentage ?? 0, weaponComponent.Data.ExplosionHitboxX);
            var ExplosionHitboxY = weaponComponent.Data.ExplosionHitboxY + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponAoEPercentage, weaponComponent.Data.ExplosionHitboxY)
                + (int)MathExtended.Percentage(perkBonus?.WeaponAoEPercentage ?? 0, weaponComponent.Data.ExplosionHitboxY);

            // Lifespan
            Expiry expiryComponent = new Expiry(weaponComponent.Data.Lifespan);
            if (weaponComponent.Data.Explosion)
            {
                expiryComponent.OnExpiry = () =>
                {
                    var position = entity.Get<Transform2>();
                    CreateExplosion(weaponComponent.Data.StringId, weaponComponent.Data.ExplosionSprite, weaponComponent.Data.ExplosionSound, position.Position, ExplosionHitboxX,
                        ExplosionHitboxY, damage, knockback, 50, firedByEnemy, !weaponComponent.Data.HideExplosionCrater);
                };
            }
            _mainThreadDispatcher.Invoke(() => entity.Attach(expiryComponent));

            _mainThreadDispatcher.Invoke(() => entity.Attach(new WeaponProjectileComponent
            {
                Id = weaponComponent.Data.StringId,
                Damage = damage,
                DamageOnCollision = weaponComponent.Data.DamageOnCollision,
                Knockback = knockback,
                MaxPierce = weaponComponent.Data.Pierce + 1,
                Explosion = weaponComponent.Data.Explosion,
                ExplosionHitboxX = ExplosionHitboxX,
                ExplosionHitboxY = ExplosionHitboxY,
                ExplosionSprite = weaponComponent.Data.ExplosionSprite,
                ExplosionSound = weaponComponent.Data.ExplosionSound,
                IsHitSpriteDisable = weaponComponent.Data.IsHitSpriteDisable,
                ExplosionOnPiercing = weaponComponent.Data.ExplosionOnPiercing,
                ExplosionOnPiercingDelay = weaponComponent.Data.ExplosionOnPiercingDelay,
                ExplosionOnPiercingTimer = weaponComponent.Data.ExplosionOnPiercingDelay,
                FiredByEnemy = firedByEnemy,
                HideExplosionCrater = weaponComponent.Data.HideExplosionCrater,
                DestroyOtherProjectiles = weaponComponent.Data.DestroyOtherProjectiles,
            }));
            return entity;
        }

        public Entity CreateWeaponArea(Vector2 position, Facing facing, Weapon data, Entity emitter = null, bool firedByEnemy = false, float rotation = 0, bool isPrimary = false, Perk? perkBonus = null)
        {
            var entity = _world.CreateEntity();
            CreateWeaponArea(entity, position, facing, data, emitter, firedByEnemy, rotation, isPrimary, perkBonus);
            return entity;
        }

        public Entity CreateWeaponArea(Entity entity, Vector2 position, Facing facing, Weapon data, Entity emitter = null, bool firedByEnemy = false, float rotation = 0, bool isPrimary = false, Perk? perkBonus = null)
        {
            var orientation = data.OrientedFromEntityDirection ? (facing == Facing.Right ? 1 : -1) : 1;
            var finalPosition = new Vector2(position.X + (data.OffsetX * Config.PHYSICS_ENGINE_SCALE) * orientation,
                position.Y + (data.OffsetY * Config.PHYSICS_ENGINE_SCALE));

            // Sprite
            AnimatedSprite? animatedSprite = null;
            if (data.EffectSprite != null)
            {
                animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, data.EffectSprite, "anim");
                if (data.IsOnTopOfEverything)
                    animatedSprite.Depth = 0.3f;
                else
                    animatedSprite.Depth = -0.1f;

                if (!data.AreaFollowEntityPosition)
                    animatedSprite.Effect = facing == Facing.Right ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                entity.Attach(animatedSprite);
            }

            // Lifespan
            Expiry expiryComponent = new Expiry(data.Lifespan, !data.IndependentSpriteLifespan);
            if (data.IndependentSpriteLifespan)
            {
                expiryComponent.OnExpiry = () =>
                {
                    if (entity.Has<Body>())
                    {
                        _physicsSimulation.RemoveBodyInWorld(entity.Get<Body>());
                        entity.Detach<Body>();
                    }
                };

                // Separate lifespan, so the entity is detroyed at the end of the animation
                if (animatedSprite != null)
                    animatedSprite.Play("anim").OnCompleted += () =>
                    {
                        _world.DestroyEntity(entity.Id);
                    };
            }

            entity.Attach(expiryComponent);

            // Audio
            if (data.Sounds != null && data.Sounds.Count > 0)
            {
                var soundEffect = ResourceManager.GetInstance().LoadSoundEffect(_contentManager, data.Sounds[RNG.Next(data.Sounds.Count)]);
                AudioMixer.GetInstance().Play(soundEffect, isPrimary ? ResourceManager.MIXER[(int)Mixer.WeaponMain] : ResourceManager.MIXER[(int)Mixer.WeaponAdditional]);
            }

            // Transform
            entity.Attach(new Transform2(finalPosition, rotation));

            // Body
            _mainThreadDispatcher.Invoke(() =>
            {
                var body = _physicsSimulation.GetWorld().CreateBody(finalPosition / Config.PHYSICS_ENGINE_SCALE, 0, PhysicsWorld.BodyType.Dynamic);
                body.IgnoreGravity = true;

                var fixture = body.CreateRectangle(data.HitboxX, data.HitboxY, 0.0f, Vector2.Zero);
                fixture.Tag = entity.Id;
                fixture.IsSensor = true;
                if (firedByEnemy)
                {
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.EnemyWeapon;
                    fixture.CollidesWith = (PhysicsWorld.Category)(Category.Weapon | Category.Player);
                }
                else
                {
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.Weapon;
                    fixture.CollidesWith = (PhysicsWorld.Category)(Category.EnemyWeapon | Category.Enemy);
                }
                entity.Attach(body);
            });

            // Calculate bonuses
            var damage = data.Damage + (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponDamagePercentage, data.Damage)
                + (int)MathExtended.Percentage(perkBonus?.WeaponDamagePercentage ?? 0, data.Damage);
            var knockback = data.Knockback + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponKnockbackPercentage, data.Knockback)
                + (int)MathExtended.Percentage(perkBonus?.WeaponKnockbackPercentage ?? 0, data.Knockback);

            // Weapon area component
            entity.Attach(new WeaponAreaComponent
            {
                Id = data.StringId,
                Emitter = emitter,
                Damage = damage,
                Knockback = knockback,
                Lifespan = data.Lifespan,
                IndependentSpriteLifespan = data.IndependentSpriteLifespan,
                OrientedFromEntityDirection = data.OrientedFromEntityDirection,
                IsHitSpriteDisable = data.IsHitSpriteDisable,
                FollowEntityPosition = data.AreaFollowEntityPosition,
                OffsetX = data.OffsetX,
                OffsetY = data.OffsetY,
                DestroyOtherProjectiles = data.DestroyOtherProjectiles,
            });
            return entity;
        }

        private string GetOrbTexture(int xpValue)
        {
            foreach (var range in _gameData.XPOrb.XPRange)
            {
                if (xpValue <= range.Range)
                    return range.Sprite;
            }

            // Return a default texture if no range matches
            return ResourceManager.XP_ANIM_TEXTURE;
        }

        public Entity CreateXPOrb(Vector2 position, float XP, bool isBig = false)
        {
            if (ResourceManager.MAXIMUM_XP != 0 && _xpOrbSystem.GetCount() >= ResourceManager.MAXIMUM_XP && !isBig)
                return null;

            var entity = _world.CreateEntity();

            string texturePath = string.Empty;
            if (isBig)
                texturePath = ResourceManager.BIG_XP_ANIM_TEXTURE;
            else
                texturePath = GetOrbTexture((int)XP); // Can struggle performance?

            var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, texturePath, "anim");
            animatedSprite.Depth = -4.0f;

            entity.Attach(animatedSprite);
            entity.Attach(new Transform2(position));

            var body = _physicsSimulation.GetWorld().CreateBody(position / Config.PHYSICS_ENGINE_SCALE, 0, BodyType.Static);
            body.IgnoreGravity = true;
            var fixture = body.CreateRectangle(isBig ? _gameData.XPOrb.MergedHitboxX : _gameData.XPOrb.HitboxX, isBig ? _gameData.XPOrb.MergedHitboxY : _gameData.XPOrb.HitboxY, 0.0f, Vector2.Zero);
            fixture.Tag = entity.Id;
            fixture.IsSensor = true;
            fixture.CollisionCategories = (PhysicsWorld.Category)Category.Player;
            entity.Attach(body);

            entity.Attach(new XPOrbComponent
            {
                XP = XP,
                IsBig = isBig,
            });
            entity.Attach(new AudioSourceEffectComponent("sound", ResourceManager.XP_SOUND, _contentManager));
            return entity;
        }

        public void CreateTile(int x, int y, int width, int height)
        {
            var entity = _world.CreateEntity();

            var body = _physicsSimulation.GetWorld().CreateBody(new Vector2((x + width / 2) / Config.PHYSICS_ENGINE_SCALE,
                (y + height / 2) / Config.PHYSICS_ENGINE_SCALE), 0, PhysicsWorld.BodyType.Static);
            var fixture = body.CreateRectangle(width / Config.PHYSICS_ENGINE_SCALE,
                height / Config.PHYSICS_ENGINE_SCALE, 0.0f, Vector2.Zero);
            fixture.CollisionCategories = (PhysicsWorld.Category)Category.Wall;

            entity.Attach(body);
        }

        public void CreateExplosion(string id, string sprite, string sound, Vector2 position, float hitboxX, float hitboxY, int damage, float knockback, float lifespan, bool firedByEnemy, bool crater)
        {
            var weaponExplosion = new Weapon();
            weaponExplosion.StringId = id;
            weaponExplosion.EffectSprite = sprite ?? ResourceManager.DEFAULT_EXPLOSION_TEXTURE;

            if (sound != null && sound != string.Empty)
                weaponExplosion.Sounds = [sound];

            weaponExplosion.HitboxX = hitboxX;
            weaponExplosion.HitboxY = hitboxY;
            weaponExplosion.Damage = damage;
            weaponExplosion.Knockback = knockback;
            weaponExplosion.Lifespan = lifespan;
            weaponExplosion.IndependentSpriteLifespan = true;
            weaponExplosion.IsOnTopOfEverything = true;

            // Create explosion
            CreateWeaponArea(position, Facing.Right, weaponExplosion, null, firedByEnemy, (float)(Math.PI * 2 * RNG.NextDouble()));

            // Create decal
            if (crater)
                CreateDecal(ResourceManager.DEFAULT_EXPLOSION_CRATER_TEXTURE, new Vector2(position.X, position.Y), Color.White, (float)(Math.PI * 2 * RNG.NextDouble()));
        }

        public void CreateDecal(string textureName, Vector2 position, Color tint, float rotation = 0.0f)
        {
            var entity = _world.CreateEntity();
            CreateDecal(entity, textureName, position, tint, rotation);
        }

        public void CreateDecal(Entity entity, string textureName, Vector2 position, Color tint, float rotation = 0.0f)
        {
            var texture = ResourceManager.GetInstance().LoadTexture2D(_contentManager, _graphicsDevice, textureName);

            entity.Attach(new Transform2(position, rotation));

            var sprite = new Sprite(texture);
            sprite.Depth = -5.0f;
            sprite.Color = tint;
            entity.Attach(sprite);

            entity.Attach(new DecalComponent { Duration = _decalDuration });
        }

        public void CreateScore(Entity entity, string text, Vector2 position)
        {
            entity.Attach(new Transform2(position));
            entity.Attach(new ScoreComponent { Text = text, Duration = ResourceManager.SCORE_DURATION, YOffset = ResourceManager.SCORE_YOFFSET });
        }

        public void CreateScore(string text, Vector2 position)
        {
            var entity = _world.CreateEntity();
            CreateScore(entity, text, position);
        }

        public void CreateEffect(string textureName, Vector2 position, Color tint, Facing facing = Facing.Left)
        {
            var entity = _world.CreateEntity();
            CreateEffect(entity, textureName, position, tint, facing);
        }

        public void CreateEffect(Entity entity, string textureName, Vector2 position, Color tint, Facing facing = Facing.Left)
        {
            if (!(textureName != null && textureName.Length > 0))
                return;

            entity.Attach(new Transform2(position));

            var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, textureName);
            animatedSprite.Color = tint;
            animatedSprite.Effect = facing == Facing.Right ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            animatedSprite.Depth = 0.2f;
            animatedSprite.Play("anim").OnCompleted += () =>
            {
                var id = entity.Id;
                _world.DestroyEntity(id);
            };
            entity.Attach(animatedSprite);
            entity.Attach(new EffectComponent());
        }

        public void CreateDrop(DropType type, Vector2 playerPos, Map map)
        {
            // Calculate spawn position
            Task.Run(() =>
            {
                var spawnAreas = map.GetDataObjectLayer().Objects
                            .Where(x => x.Type == "SpawnArea")
                            .ToList();

                // Set the width and height of the visible area
                int w = Config.REAL_VIRTUAL_WIDTH;
                int h = Config.REAL_VIRTUAL_HEIGHT;
                var visibleArea = new RectangleF(
                    playerPos.X - w / 2,
                    playerPos.Y - h / 2,
                    w, h);

                Vector2? spawnPosition = null;

                // First, try a random spawn area
                var spawnArea = spawnAreas[RNG.Next(spawnAreas.Count)];
                var spawnAreaObjectSize = new RectangleF(spawnArea.Position.X, spawnArea.Position.Y, spawnArea.Size.Width, spawnArea.Size.Height);
                spawnPosition = MathExtended.GetRandomPositionInRectangleWithExclusions(spawnAreaObjectSize, new List<RectangleF> { visibleArea });

                // If no valid position was found in the random area, loop through the remaining spawn areas
                if (spawnPosition == null)
                {
                    foreach (var nextSpawnArea in spawnAreas)
                    {
                        if (nextSpawnArea != spawnArea) // Skip the initially chosen random area
                        {
                            var nextSpawnAreaObjectSize = new RectangleF(nextSpawnArea.Position.X, nextSpawnArea.Position.Y, nextSpawnArea.Size.Width, nextSpawnArea.Size.Height);
                            spawnPosition = MathExtended.GetRandomPositionInRectangleWithExclusions(nextSpawnAreaObjectSize, new List<RectangleF> { visibleArea });

                            // If a valid position is found in the current spawn area, break the loop
                            if (spawnPosition != null)
                                break;
                        }
                    }
                }

                // If no valid spawn position is found after trying the random area and others, abort the spawn operation
                if (spawnPosition == null)
                    return;

                // Get sprite & sound based on drop type
                string texturePath = "";
                string soundPath = "";
                switch (type)
                {
                    case DropType.HEALTH:
                        texturePath = _gameData.Garbage.DropHealthSprite;
                        soundPath = _gameData.Garbage.DropHealthSound;
                        break;
                    case DropType.LEVEL_UP:
                        texturePath = _gameData.Garbage.DropLevelUpSprite;
                        soundPath = _gameData.Garbage.DropLevelUpSound;
                        break;
                    case DropType.FALLOUT:
                        texturePath = _gameData.Garbage.DropFalloutSprite;
                        soundPath = _gameData.Garbage.DropFalloutSound;
                        break;
                    case DropType.TELEPORT:
                        texturePath = _gameData.Garbage.DropTeleportSprite;
                        soundPath = _gameData.Garbage.DropTeleportSound;
                        break;
                    case DropType.MAGNET:
                        texturePath = _gameData.Garbage.DropMagnetSprite;
                        soundPath = _gameData.Garbage.DropMagnetSound;
                        break;
                    case DropType.DAMAGE_BOOST:
                        texturePath = _gameData.Garbage.DropDamageSprite;
                        soundPath = _gameData.Garbage.DropDamageSound;
                        break;
                    case DropType.SPEED_BOOST:
                        texturePath = _gameData.Garbage.DropSpeedSprite;
                        soundPath = _gameData.Garbage.DropSpeedSound;
                        break;
                    case DropType.OVERSHIELD:
                        texturePath = _gameData.Garbage.DropOvershieldSprite;
                        soundPath = _gameData.Garbage.DropOvershieldSound;
                        break;
                }

                // Now generate the entity
                _mainThreadDispatcher.Invoke(() =>
                {
                    var entity = _world.CreateEntity();

                    // Sprite
                    var animatedSprite = ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, _graphicsDevice, texturePath, "anim");
                    entity.Attach(animatedSprite);

                    // Sound
                    entity.Attach(new AudioSourceEffectComponent("sound", soundPath, _contentManager));

                    // Position
                    entity.Attach(new Transform2(spawnPosition));

                    // Body
                    var body = _physicsSimulation.GetWorld().CreateBody((Vector2)(spawnPosition / Config.PHYSICS_ENGINE_SCALE), 0, BodyType.Dynamic);
                    body.IgnoreGravity = true;
                    var fixture = body.CreateRectangle(_gameData.Garbage.DropHitboxX, _gameData.Garbage.DropHitboxY, 0.0f, Vector2.Zero);
                    fixture.Tag = entity.Id;
                    fixture.IsSensor = true;
                    fixture.CollisionCategories = (PhysicsWorld.Category)Category.Player;
                    entity.Attach(body);

                    // Drop Component
                    entity.Attach(new DropComponent { DropType = type });

                    // Play drop spawn sound if available
                    if (_gameData.Garbage.DropSpawnSound != null)
                    {
                        var soundEffect = ResourceManager.GetInstance().LoadSoundEffect(_contentManager, _gameData.Garbage.DropSpawnSound);
                        AudioMixer.GetInstance().Play(soundEffect, ResourceManager.MIXER[(int)Mixer.UI]);
                    }
                });
            });
        }

        public static bool EntityIsVisible(Vector2 entityPos, Vector2 playerPos, int margin = 5)
        {
            int w = Config.REAL_VIRTUAL_WIDTH + margin;
            int h = Config.REAL_VIRTUAL_HEIGHT + margin;

            var visibleArea = new AABB(playerPos, w, h);
            return visibleArea.Contains(ref entityPos);
        }

        public static bool EntityIsVisible(Vector2 entityPos, Vector2 playerPos, int width = 5, int height = 5)
        {
            int w = Config.REAL_VIRTUAL_WIDTH + width;
            int h = Config.REAL_VIRTUAL_HEIGHT + height;

            var visibleArea = new AABB(playerPos, w, h);
            return visibleArea.Contains(ref entityPos);
        }

        public ContentManager GetContentManager()
        {
            return _contentManager;
        }

        public World GetWorld()
        {
            return _world;
        }

        public EnemySystem GetEnemySystem()
        {
            return _enemySystem;
        }
    }
}
