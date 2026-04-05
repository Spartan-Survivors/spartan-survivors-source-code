using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Helpers;
using BathrobeCore.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Collision;
using nkast.Aether.Physics2D.Dynamics;
using SharpDX.Direct2D1.Effects;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Screens;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PhysicsWorld = nkast.Aether.Physics2D.Dynamics;

namespace SpartanSurvivors.Shared.Systems
{
    public struct FindClosestEntityResult
    {
        public int EntityId { get; set; }
        public Vector2 EntityPosition { get; set; }

        public FindClosestEntityResult(int entityId, Vector2 entityPosition) { EntityId = entityId; EntityPosition = entityPosition; }
    }
    public class EnemySystem : EntityProcessingSystem
    {
        private static readonly Random RNG = new Random();

        private readonly int DESPAWN_DISTANCE = (int)(Config.REAL_VIRTUAL_HEIGHT / 2 * 1.4f);

        private bool _isIdle = false;
        private int _enemyCount = 0;
        private InGameScreen _inGameScreen;

        private ComponentMapper<Body> _bodyMapper;
        private ComponentMapper<EnemyComponent> _enemyMapper;
        private ComponentMapper<AnimatedSprite> _spriteMapper;
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<HealthComponent> _healthMapper;
        private ComponentMapper<OpaqueEffectComponent> _opaqueEffectMapper;
        private ComponentMapper<WeaponComponentManager> _weaponComponentManager;
        private ComponentMapper<BossComponent> _bossComponentManager;

        private int _playerEntityId = -1;
        private Transform2 _playerTransform;
        private OrthographicCamera _camera;

        private float _closestEntitySize = 10;
        private FindClosestEntityResult _closestEntityResult;

        private int _numberOfKill = 0;
        private int _numberOfKillMelee = 0;

        private EntityFactory _entityFactory;
        private SpawnSystem _spawnSystem;
        private PhysicsSimulation _physicsSimulation;

        private Dispatcher _mainThreadDispatcher;
        private SoundLimiter _hurtSoundLimiter;
        private SoundLimiter _deathSoundLimiter;

        // Respawn
        float _respawnTimer = 0.0f;
        bool _respawnStarted = false;
        List<Task<int>> _respawnEntitiesTask = new List<Task<int>>();
        private Task _respawnOperation = null;

        public EnemySystem(InGameScreen game, SpawnSystem spawnSystem, PhysicsSimulation physicsSimulation)
            : base(Aspect.All(typeof(Body), typeof(EnemyComponent), typeof(Transform2), typeof(HealthComponent)))
        {
            _inGameScreen = game;
            _spawnSystem = spawnSystem;
            _physicsSimulation = physicsSimulation;
            _mainThreadDispatcher = new Dispatcher();

            if ((SoundLimiterTypes)game.GetGame().GetGameData().Garbage.EnemySoundLimiterType == SoundLimiterTypes.ByTimer)
            {
                var soundLimiterInit = new SoundLimiterByTimerInit();
                soundLimiterInit.SoundEffect = ResourceManager.GetInstance().LoadSoundEffect(game.GetContentManager(), ResourceManager.ENEMY_DEATH_SOUND);
                soundLimiterInit.TimeBetweenInstance = game.GetGame().GetGameData().Garbage.EnemySoundLimiterValue;
                _deathSoundLimiter = new SoundLimiter(soundLimiterInit);

                soundLimiterInit.SoundEffect = ResourceManager.GetInstance().LoadSoundEffect(game.GetContentManager(), ResourceManager.ENEMY_HURT_SOUND);
                _hurtSoundLimiter = new SoundLimiter(soundLimiterInit);
            }
            else // ByNumber
            {
                var soundLimiterInit = new SoundLimiterByNumberInit();
                soundLimiterInit.SoundEffect = ResourceManager.GetInstance().LoadSoundEffect(game.GetContentManager(), ResourceManager.ENEMY_DEATH_SOUND);
                soundLimiterInit.MaxInstance = (int)game.GetGame().GetGameData().Garbage.EnemySoundLimiterValue;
                _deathSoundLimiter = new SoundLimiter(soundLimiterInit);

                soundLimiterInit.SoundEffect = ResourceManager.GetInstance().LoadSoundEffect(game.GetContentManager(), ResourceManager.ENEMY_HURT_SOUND);
                _hurtSoundLimiter = new SoundLimiter(soundLimiterInit);
            }
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _enemyMapper = mapperService.GetMapper<EnemyComponent>();
            _bodyMapper = mapperService.GetMapper<Body>();
            _spriteMapper = mapperService.GetMapper<AnimatedSprite>();
            _transformMapper = mapperService.GetMapper<Transform2>();
            _healthMapper = mapperService.GetMapper<HealthComponent>();
            _opaqueEffectMapper = mapperService.GetMapper<OpaqueEffectComponent>();
            _weaponComponentManager = mapperService.GetMapper<WeaponComponentManager>();
            _bossComponentManager = mapperService.GetMapper<BossComponent>();
        }

        public void SetCamera(OrthographicCamera camera)
        {
            _camera = camera;
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void SetEntityToFollow(int entityId)
        {
            _playerEntityId = entityId;
        }

        protected override void OnEntityRemoved(int entityId)
        {
            if (_closestEntityResult.EntityId == entityId)
            {
                _closestEntityResult.EntityId = -1;
                _closestEntityResult.EntityPosition = Vector2.Zero;
                _closestEntitySize = 10;
            }
            base.OnEntityRemoved(entityId);
        }

        public override void Begin(GameTime gameTime)
        {
            if (_playerEntityId == -1)
                return;
            _enemyCount = 0;

            _playerTransform = _transformMapper.Get(_playerEntityId);

            _respawnTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            _deathSoundLimiter.Update(gameTime);
            _hurtSoundLimiter.Update(gameTime);

            if (_playerTransform != null)
                _closestEntityResult = FindClosestEntity(_playerTransform.Position, _inGameScreen.GetPhysicsSimulation().GetWorld());
            else
            {
                _closestEntityResult.EntityId = -1;
                _closestEntityResult.EntityPosition = Vector2.Zero;
            }

            if (_respawnStarted == false
                && _respawnEntitiesTask.Count == 0
                && _respawnTimer > ResourceManager.RESPAWN_TIMER
                && ActiveEntities.Count > ResourceManager.RESPAWN_TOTAL_ACTIVATION)
            {
                _respawnStarted = true;
            }
        }

        public FindClosestEntityResult FindClosestEntity(Vector2 playerPosition, PhysicsWorld.World world)
        {
            playerPosition /= Config.PHYSICS_ENGINE_SCALE;

            float minDistance = float.MaxValue;
            int closestEntity = -1;
            Vector2 closestEntityPosition = Vector2.Zero;

            // Use broadphase collision detection to get potential nearby entities
            AABB playerAABB = new AABB(playerPosition, _closestEntitySize, _closestEntitySize);
            List<Fixture> potentialEntities = new List<Fixture>();
            world.QueryAABB(fixture =>
            {
                potentialEntities.Add(fixture);
                return true;
            }, ref playerAABB);

            foreach (var fixture in potentialEntities)
            {
                if (fixture != null && fixture.CollisionCategories == (PhysicsWorld.Category)Category.Enemy)
                {
                    var body = fixture.Body;
                    if (fixture.Tag != null)
                    {
                        var entityId = (int)fixture.Tag;
                        var distance = Vector2.Distance(playerPosition, body.Position);

                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            closestEntity = entityId;
                            closestEntityPosition = body.Position;
                        }
                    }
                }
            }

            if (minDistance == float.MaxValue && _closestEntitySize < 200)
                _closestEntitySize += 10;
            else
                _closestEntitySize = 10;

            return new FindClosestEntityResult(closestEntity, closestEntityPosition * Config.PHYSICS_ENGINE_SCALE);
        }

        public override void End()
        {
            _respawnStarted = false;
            if (_respawnEntitiesTask.Count > 0 && _respawnEntitiesTask.Last().IsCompleted && _respawnOperation == null)
            {
                _respawnOperation = new Task(() =>
                {
                    var currentId = -1;
                    var respawnCount = 0;
                    var playerRotation = GetEntity(_playerEntityId).Get<PlayerComponent>().WeaponRotation;

                    for (var i = 0; i < _respawnEntitiesTask.Count; i++)
                    {
                        currentId = _respawnEntitiesTask[i].Result;
                        if (currentId == -1) continue;

                        // Get the body
                        var body = _bodyMapper.Get(currentId);
                        if (body == null)
                            continue;

                        // Calculate the new position
                        var newPosition = _spawnSystem.RandomPosition(
                             _camera.RealCenter,
                             playerRotation);

                        // Move
                        if (!newPosition.HasValue) // Abord if no spawn area are found
                            return;
                        _mainThreadDispatcher.Invoke(() => body.Position = (Vector2)(newPosition / Config.PHYSICS_ENGINE_SCALE));

                        respawnCount++;
                        if (respawnCount > ResourceManager.RESPAWN_MAXIMUM)
                            break;
                    }
                    _mainThreadDispatcher.Invoke(() =>
                    {
                        _respawnTimer = 0.0f;
                        _respawnEntitiesTask.Clear();
                        _respawnOperation = null;
                    });
                });
                _respawnOperation.Start();
            }

            if (_mainThreadDispatcher.Count > 4)
            {
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
            }
            else
                _mainThreadDispatcher.WorkLoop();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            if (_playerEntityId == -1)
                return;

            var body = _bodyMapper.Get(entityId);
            var enemy = _enemyMapper.Get(entityId);
            var transform = _transformMapper.Get(entityId);
            var sprite = _spriteMapper.Get(entityId);
            var health = _healthMapper.Get(entityId);

            if (body == null || enemy == null || transform == null || sprite == null || health == null)
                return;

            if (_isIdle)
            {
                sprite.Play("idle");
                return;
            }

            if (health.TakeDamage && !_opaqueEffectMapper.Has(entityId))
            {
                if (health.IsAlive)
                {
                    sprite.Color = new Color(EnemyComponent.TakeDamageColorR, EnemyComponent.TakeDamageColorG, EnemyComponent.TakeDamageColorB);
                    _hurtSoundLimiter.PlaySound(ResourceManager.MIXER[(int)Mixer.UI]);
                }
                else
                    sprite.Color = new Color(enemy.BloodColorR, enemy.BloodColorG, enemy.BloodColorB);

                _opaqueEffectMapper.Put(entityId, new OpaqueEffectComponent(EnemyComponent.TakeDamageDuration, EnemyComponent.TakeDamageDeathDuration));
            }

            if (!health.IsAlive)
            {
                sprite.Color = new Color(enemy.BloodColorR, enemy.BloodColorG, enemy.BloodColorB);

                // Go to death state
                enemy.State = Components.EnemyData.State.Death;

                var takeDamageByWeaponId = health.TakeDamageByWeaponId;

                // Update stats
                _numberOfKill++;

                if (takeDamageByWeaponId == _inGameScreen.GetGameData().Garbage.MeleeWeapon)
                    _inGameScreen.GetGame().GetGamePlatformAPI()?.UnlockAchievement(Achievement.BRAWLER);

                // Hurt sound
                _deathSoundLimiter.PlaySound(ResourceManager.MIXER[(int)Mixer.UI]);

                // Delete some components
                _physicsSimulation.RemoveBodyInWorld(body);
                _bodyMapper.Delete(entityId);

                if (_weaponComponentManager.Has(entityId))
                    _weaponComponentManager.Delete(entityId);

                // Create XP
                _ = Task.Run(() =>
                {
                    float adjustedSpawnRate = enemy.XPSpawnPercentage + MathExtended.Percentage(Global.GlobalStatisticsBonus.XPSpawnRatePercentage, enemy.XPSpawnPercentage);
                    if (RNG.Next(0, 101) < adjustedSpawnRate)
                    {
                        _mainThreadDispatcher.Invoke(() => _entityFactory.CreateXPOrb(transform.Position,
                            enemy.XP + MathExtended.Percentage(Global.GlobalStatisticsBonus.XPPercentage, enemy.XP)
                        ));
                    }
                });

                if (_mainThreadDispatcher.Count < 50)
                {
                    // Blood splash effect
                    _mainThreadDispatcher.Invoke(() => _entityFactory.CreateEffect(
                        (enemy.BloodSplashSprite != null && enemy.BloodSplashSprite.Length > 0) ? enemy.BloodSplashSprite : ResourceManager.BLOOD_SPLASH,
                        transform.Position, new Color(enemy.BloodColorR, enemy.BloodColorG, enemy.BloodColorB), enemy.Facing
                    ));

                    // Create score component
                    if (ResourceManager.SCORE_SCALE > 0)
                        _mainThreadDispatcher.Invoke(() => _entityFactory.CreateScore($"+{enemy.Score}", new Vector2(transform.Position.X, transform.Position.Y - sprite.TextureRegion.Height / 2 - 1.0f)));
                }

                // Add score
                _inGameScreen.AddToScore((ulong)Math.Round(enemy.Score + MathExtended.Percentage(Global.GlobalStatisticsBonus.ScorePercentage, enemy.Score)));

                // Blood decal
                _entityFactory.CreateDecal(ResourceManager.BLOOD_DECAL,
                    new Vector2(transform.Position.X, transform.Position.Y + sprite.TextureRegion.Height / 2 - 10.0f),
                    new Color(enemy.BloodColorR, enemy.BloodColorG, enemy.BloodColorB),
                    (float)(Math.PI * 2 * RNG.NextDouble()));

                // Achievement
                if (_bossComponentManager.Has(entityId) && enemy.StringId == "bb611708-bd0a-4417-bda7-d1de11a1a898")
                    _inGameScreen.GetGame().GetGamePlatformAPI()?.UnlockAchievement(Achievement.I_THOUGHT_YOU_WHERE_STRONGER);

                // Run the task, this compute can be async
                _ = Task.Run(() =>
                {
                    AnalyticsManager.GetInstance().BatchedTrackEvent("kill_enemy", new Dictionary<string, object>() {
                        { "id", enemy.StringId },
                        { "name", enemy.Name } ,
                        { "by_weapon_id", takeDamageByWeaponId }
                    });

                    sprite.Play("death").OnCompleted += () =>
                    {
                        _mainThreadDispatcher.Invoke(() =>
                        {
                            DestroyEntity(entityId);
                        });
                    };

                    // SpawnUnitsOnDeath
                    if (enemy.SpawnUnitsOnDeath && !_inGameScreen.IsFinished())
                    {
                        _inGameScreen.GetGameData().EnemiesDictionary.TryGetValue(enemy.SpawnUnitsOnDeathUnitId, out var enemyData);
                        if (enemyData != null)
                        {
                            if (enemy.SpawnUnitsOnDeathAnim == Structs.SpawnUnitsOnDeathAnimEnum.Ejection)
                            {
                                Facing facing = Facing.Right;
                                float angle = 20.0f;
                                for (var i = 0; i < enemy.SpawnUnitsOnDeathAmount; i++)
                                {
                                    var facingCopy = facing;
                                    var newAngle = angle + ((float)RNG.NextDouble() * 100.0f);
                                    _mainThreadDispatcher.Invoke(() => _entityFactory.CreateEnemyCurve(transform.Position, enemyData, facingCopy, newAngle, -320, 40));

                                    facing = (facing == Facing.Right ? Facing.Left : Facing.Right);
                                    if ((i + 1) % 2 == 0)
                                        angle *= 2.0f;
                                }
                            }
                            else
                            {
                                for (var i = 0; i < enemy.SpawnUnitsOnDeathAmount; i++)
                                    _mainThreadDispatcher.Invoke(() => _entityFactory.CreateEnemy(transform.Position, enemyData));
                            }
                        }
                    }
                });

                return;
            }

            enemy.DoDamageCooldown += gameTime.ElapsedGameTime.TotalMilliseconds;
            if (enemy.DoDamage == true)
            {
                if (enemy.DoDamageCooldown >= enemy.DoDamageCooldownDuration
                    + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveDamageCooldownPercentage, (float)enemy.DoDamageCooldownDuration))
                {
                    var playerHealth = GetEntity(_playerEntityId).Get<ShieldComponent>();
                    playerHealth.AddDamage((int)(enemy.Damage + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveDamagePercentage, enemy.Damage)));
                    enemy.DoDamageCooldown = 0;
                }
            }

            // This entity is alive
            _enemyCount++;

            // Move to the player
            var dir = _playerTransform.Position - transform.Position;

            if (dir.X < 0)
                enemy.Facing = Facing.Left;
            else
                enemy.Facing = Facing.Right;

            // Apply the movement
            if (dir != Vector2.Zero)
            {
                enemy.Orientation = dir;
                dir.Normalize();
                var force = dir * (enemy.Speed + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveSpeedPercentage, enemy.Speed));
                body.ApplyForce(force);
            }

            if (sprite != null)
                sprite.Effect = enemy.Facing == Facing.Right ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (_respawnStarted == true)
            {
                var e = new Task<int>(() =>
                {
                    if (RNG.NextDouble() < 0.5 && Vector2.Distance(_camera.RealCenter, transform.Position) > DESPAWN_DISTANCE)
                    {
                        if (!EntityFactory.EntityIsVisible(transform.Position, _camera.RealCenter, 30))
                            return entityId;
                        else
                            return -1;
                    }
                    return -1;
                });
                e.Start();
                _respawnEntitiesTask.Add(e);
            }
        }

        public void KillAll()
        {
            foreach (var entityId in ActiveEntities)
            {
                var health = _healthMapper.Get(entityId);
                health?.AddDamage(100000);
            }
        }

        public int GetClosestEntityToPlayer()
        {
            return _closestEntityResult.EntityId;
        }

        public Vector2 GetClosestEntityToPlayerPosition()
        {
            return _closestEntityResult.EntityPosition;
        }

        public int GetNumberOfKill()
        {
            return _numberOfKill;
        }

        public int GetNumberOfKillMelee()
        {
            return _numberOfKillMelee;
        }

        public int GetNumberOfEnemies()
        {
            return _enemyCount;
        }

        public void SetIdle(bool idle)
        {
            _isIdle = idle;
        }
    }
}
