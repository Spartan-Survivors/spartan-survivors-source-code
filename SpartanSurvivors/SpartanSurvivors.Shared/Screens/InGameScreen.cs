using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.BitmapFonts;
using BathrobeCore.ECS;
using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.Sprites;
using BathrobeCore.UI;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Screens.InGame;
using SpartanSurvivors.Shared.Structs;
using SpartanSurvivors.Shared.Systems;
using SpartanSurvivors.Shared.Systems.Renderers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared.Screens
{
    public struct PlayerData
    {
        public string HealthColor { get; set; }
        public string ShieldColor { get; set; }
        public string OvershieldColor { get; set; }
        public string WeaponCursor { get; set; }
    };

    public class InGameScreen : GameScreenExtended
    {
        private readonly ContentManager _contentManager;

        private new GameMain Game => (GameMain)base.Game;

        private SpriteBatch _spriteBatch;
        private EntityFactory _entityFactory;
        private GlobalRenderer _globalRenderer;
        private PlayerOnlyRenderer _playerOnlyRenderer;
#if TOOLKIT && TOOLKIT_GAME
        private DebugOverlay _debugOverlay;
#endif

        private World _world;
        private Player _player;
        private OrthographicCamera _camera;

        private Task _pickRandomRewardsTask;
        private KeyboardStateExtended _keyboardStateExtended;
        private GamePadStateExtended _gamePadStateExtended;

        // World
        private Entity _playerEntity;
        private PlayerComponent _playerComponent;
        private Transform2 _playerTransform;

        private Level _level;
        private string _levelId;
        private PhysicsSimulation _physicsSimulation;

        private LevelUp _levelUp;
        private GameOverVictory _gameOverVictory;
        private Loadout _loadout;

        private EnemySystem _enemySystem;
        private SpawnSystem _spawnSystem;
        private XPOrbSystem _xpOrbSystem;
        private SoundEffect _levelUpSoundEffect;
        private BitmapFont _defaultBitmapFont;
        private BossSystem _bossSystem;

        private int _weaponCount;

        private GameTime _scaledGameTime = new GameTime();
        private readonly SettingsManager _settingsManager = SettingsManager.GetInstance();
        private double _gameDuration = 0.0;

        // State
        private ulong _globalScore;
        private bool _gameIsFinished = false;
        private bool _isPauseOpen;
        private bool _isOverlayOpen;

        private float _finalTimeScale;
        private bool _canChangeTimeScale = true;

        private readonly RefBool _isPaused = new(false);

        // Cache
        private int _cachedMapWidth;
        private int _cachedMapHeight;

        public InGameScreen(GameMain game, string levelId) : base(game)
        {
            _contentManager = new ContentManager(game.Services) { RootDirectory = game.Content.RootDirectory };

            _levelId = levelId;
            _finalTimeScale = _settingsManager.GetSettings().TimeScale;
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "InGame");
            Global.IsActive = true;
            Global.GlobalEndlessPowerCyclePercentage = 0; // Reset
        }

        public override async Task LoadContentAsync()
        {
#if TOOLKIT && TOOLKIT_GAME
            _debugOverlay = new DebugOverlay(Game, this);
#endif

            var savedData = Game.GetSavedData();
            _camera = new OrthographicCamera(GraphicsDevice);
            _physicsSimulation = new PhysicsSimulation();

            {
                var playerId = Game.GetGameData().Garbage.DefaultPlayerId;
                if (!(Game.GetSavedData().Player == string.Empty || Game.GetSavedData().Player.Length == 0))
                    playerId = Game.GetSavedData().Player;
                _player = Game.GetGameData().Players.Find(x => x.StringId == playerId).Clone();
            }

            var playerSystem = new PlayerSystem(_player, this);
            var weaponSystem = new WeaponSystem(GetGameData());
            var weaponAreaProjectileSystem = new WeaponAreaProjectileSystem();
            _spawnSystem = new SpawnSystem();
            _spawnSystem.SetGameData(Game.GetGameData());
            _spawnSystem.SetGameSave(savedData);
            _enemySystem = new EnemySystem(this, _spawnSystem, _physicsSimulation);
            _xpOrbSystem = new XPOrbSystem();
            var rainfallSystem = new RainfallSystem();
            var dropIndicatorSystem = new DropIndicatorSystem(this);
            _bossSystem = new BossSystem(this);

            // Load Assets
            _levelUpSoundEffect = ResourceManager.GetInstance().LoadSoundEffect(Content, ResourceManager.LEVEL_UP_SOUND);
            _defaultBitmapFont = Content.Load<BitmapFont>("BitmapFonts/HANDGOTN");

            _globalRenderer = new GlobalRenderer(_spriteBatch, _isPaused, _camera, _contentManager, GraphicsDevice, true);
            _playerOnlyRenderer = new PlayerOnlyRenderer(_spriteBatch, _isPaused, _camera);

            // Generate World
            _world = new WorldBuilder()
                .AddSystem(weaponSystem)
                .AddSystem(weaponAreaProjectileSystem)
                .AddSystem(playerSystem)
                .AddSystem(_enemySystem)
                .AddSystem(new ExpirySystem())
                .AddSystem(new TriggerAtTargetPositionYSystem())
                .AddSystem(new OpaqueEffectSystem())
                .AddSystem(rainfallSystem)
                .AddSystem(new DecalSystem())
                .AddSystem(new ScoreSystem())
                .AddSystem(dropIndicatorSystem)
                .AddSystem(_bossSystem)
                .AddSystem(new DecalRenderer(_spriteBatch, _isPaused, _camera, _contentManager, GraphicsDevice))
                .AddSystem(new XPOrbRenderer(_spriteBatch, _isPaused, _camera, _contentManager, GraphicsDevice))
                .AddSystem(_globalRenderer)
                .AddSystem(_playerOnlyRenderer)
                .AddSystem(new RenderRainfall(GraphicsDevice))
                .AddSystem(new ScoreRenderer(_spriteBatch, _camera, _contentManager, GraphicsDevice, _defaultBitmapFont))
#if TOOLKIT && TOOLKIT_GAME
                .AddSystem(new HitboxRenderSystem(_spriteBatch, GraphicsDevice, _debugOverlay.GetShowHitbox(), _camera))
#endif
                .AddSystem(_spawnSystem)
                .AddSystem(_xpOrbSystem)
                .AddSystem(new WorldSystem(_physicsSimulation.GetWorld()))
                .Build();

            // Initialize Entity Factory
            _entityFactory = new EntityFactory(_world, _enemySystem, _xpOrbSystem,
                    _physicsSimulation, _contentManager,
                    GraphicsDevice, Game.GetGameData());

            playerSystem.SetEntityFactory(_entityFactory);
            playerSystem.SetCamera(_camera);

            _xpOrbSystem.SetEntityFactory(_entityFactory);
            _xpOrbSystem.SetCamera(_camera);
            weaponAreaProjectileSystem.SetEntityFactory(_entityFactory);
            _physicsSimulation.SetEntityFactory(_entityFactory);

            // Load level
            _level = new Level(Game.GetGameData().Scenes.Where(x => x.StringId == _levelId).First(), GraphicsDevice, _contentManager, _entityFactory);
            if (_cachedMapWidth == 0 || _cachedMapHeight == 0)
            {
                var map = _level.GetMap().GetTiledMap();
                _cachedMapWidth = map.Width * map.TileWidth;
                _cachedMapHeight = map.Height * map.TileHeight;
            }

            AnalyticsManager.GetInstance().TrackEvent("game_start", new Dictionary<string, object>() {
                { "level_name", _level.GetScene().Name },
                { "level_id", _level.GetScene().StringId },
                { "difficulty_name", Game.GetGameData().DifficultiesDictionary.GetValueOrDefault(Game.GetSavedData().Difficulty)?.Name ?? "Unknown" },
                { "difficulty_id", Game.GetSavedData().Difficulty },
                { "character_name", _player.Name },
                { "character_id", _player.StringId },
                { "volume", _settingsManager.GetSettings().Volume },
                { "custom_cursor" , _settingsManager.GetSettings().IsCustomCursorEnabled },
                { "custom_game" , Game.GetSavedData().CustomGameEnabled },
                { "rank", Game.GetSavedData().Rank },
                { "time_scale", _settingsManager.GetSettings().TimeScale },
                { "unlocked_arsenal_global_perks", Game.GetSavedData().UnlockedUpgradePerksId },
                { "unlocked_arsenal_perks", Game.GetSavedData().UnlockedPerksId },
                { "unlocked_arsenal_weapons", Game.GetSavedData().UnlockedWeaponsId },
            });

            rainfallSystem.SetCurrentLevel(_level);

            _spawnSystem.SetCurrentLevel(_level);
            _spawnSystem.SetEnemySystem(_enemySystem);

            // Custom game for player
            if (savedData.CustomGameEnabled)
            {
                _player.WeaponLimit = savedData.CustomGameWeapon;
                _player.PerkLimit = savedData.CustomGamePerk;
                _player.Shield = (int)MathExtended.AdjustByPercentage(savedData.CustomGameShield, _player.Shield);
                _player.Speed = (int)MathExtended.AdjustByPercentage(savedData.CustomGameSpeed, _player.Speed);
            }

            // Load player
            _playerEntity = _entityFactory.CreatePlayer(_level.GetMap().GetSpawnPoint(), _player);
            _playerComponent = _playerEntity.Get<PlayerComponent>();
            _playerTransform = _playerEntity.Get<Transform2>();

            {
                var meleeWeapon = GetGame().GetGameData().Weapons.Find(x => x.StringId == GetGameData().Garbage.MeleeWeapon);
                _playerComponent.meleeDuration = meleeWeapon?.ReloadDelay ?? 1000;
            }

            _levelUp = new LevelUp(Game, this, _playerEntity);
            _loadout = new Loadout(Game, this, _player, _playerEntity);
            _gameOverVictory = new GameOverVictory(Game, this, Content);
            _globalRenderer.SetPlayer(_playerEntity.Id);
            _playerOnlyRenderer.SetPlayer(_playerEntity.Id);
            _playerEntity.Get<ShieldComponent>().OnDamage = (float shieldRatio, float healthRatio, float overshieldRatio) =>
            {
                GetGame().GetWebView().SendShield(shieldRatio);
                GetGame().GetWebView().SendOvershield(overshieldRatio);
                GetGame().GetWebView().SendHealth(healthRatio);
            };
            _playerEntity.Get<ShieldComponent>().OnDeath = async () =>
            {
                _gameIsFinished = true;
#if TOOLKIT && TOOLKIT_GAME
                if (_debugOverlay.GetGodMode())
                {
                    _playerEntity.Get<ShieldComponent>().AddHealth(1);
                    return;
                }
#endif

                // Remove all weapons
                _weaponCount = _playerEntity.Get<WeaponComponentManager>().Count();
                _playerEntity.Get<WeaponComponentManager>().Clear();

                var playerComponent = _playerEntity.Get<PlayerComponent>();
                playerComponent.WeaponSpriteTexture2D = null;
                playerComponent.IsDying = true;

                _playerEntity.Get<AnimatedSprite>().Play("death");
                _enemySystem.SetIdle(true);

                // Play sound
                var playerEliminatedSoundStr = Game.GetGameData().Garbage.PlayerEliminatedSound;
                if (playerEliminatedSoundStr != null && playerEliminatedSoundStr != string.Empty && playerEliminatedSoundStr.Length > 0)
                {
                    var playerEliminatedSouns = ResourceManager.GetInstance().LoadSoundEffect(Content, playerEliminatedSoundStr);
                    AudioMixer.GetInstance().Play(playerEliminatedSouns, ResourceManager.MIXER[(int)Mixer.UI]);
                }

                // Create splash decal
                var PlayerEliminatedSpriteStr = Game.GetGameData().Garbage.PlayerEliminatedSprite;
                if (PlayerEliminatedSpriteStr != null && PlayerEliminatedSpriteStr != string.Empty && PlayerEliminatedSpriteStr.Length > 0)
                {
                    var pTransform = _playerEntity.Get<Transform2>();
                    var tint = new Color(PlayerComponent.TakeDamageColorR, PlayerComponent.TakeDamageColorG, PlayerComponent.TakeDamageColorB);

                    _entityFactory.CreateEffect(PlayerEliminatedSpriteStr, pTransform.Position, tint);
                }

                await Task.Delay(2000);
                GameOver();
            };
            _playerEntity.Get<LevelComponent>().OnPoints = (int xp, float ratio) => GetGame().GetWebView().SendXP(ratio * 100);
            _playerEntity.Get<LevelComponent>().OnLevelUp = (int level, int xp) =>
            {
                GetGame().GetWebView().SendLevel(level);
                if (_gameIsFinished) return;

                AudioMixer.GetInstance().Play(_levelUpSoundEffect, ResourceManager.MIXER[(int)Mixer.UI]);

                // Await if not already finished
                _pickRandomRewardsTask.Wait();

                // Check the count, if 0, everything is already unlocked so don't show the UI
                if (_levelUp.GetRewards().Count > 0)
                {

                    if (savedData.CustomGameEnabled && savedData.CustomGameLevelUpAuto)
                    {
                        // Choose a random reward
                        var rewards = _levelUp.GetRewards();
                        var random = new Random();
                        int randomIndex = random.Next(0, rewards.Count);
                        _levelUp.GiveWeaponOrPerk(randomIndex);

                        // Update HUD loadout
                        Game.GetWebView().SendLoadout(_loadout.Generate());

                        // Pick for the next time
                        _pickRandomRewardsTask = Task.Run(() => _levelUp.PickRandomRewards());
                    }
                    else
                    {
                        SetIsPaused(true);
                        _isOverlayOpen = true;
                        GetGame().GetWebView().SendLevelUp(_levelUp.GetRewards());
                        Game.GetWebView().Focus();
                        AnalyticsManager.GetInstance().TrackEvent("open_screen", "InGameLevelUp");
                    }
                }
            };


            _spawnSystem.OnSceneEnding = async () =>
            {
                _gameIsFinished = true;

                // Remove all weapons
                _weaponCount = _playerEntity.Get<WeaponComponentManager>().Count();
                _playerEntity.Get<WeaponComponentManager>().Clear();

                // If enemies exist, make them idle
                _enemySystem.KillAll();

                // Wait 1 seconde
                await Task.Delay(1000);

                // Wait to all xp orb used by the player
                while (_xpOrbSystem.ActiveEntities.Count != 0)
                {
                    var perkComponent = _playerEntity.Get<PerkComponentManager>();
                    perkComponent.AdditionalMagnetism = 9999;
                    perkComponent.CalculateBonuses();

                    await Task.Delay(100); // Poll every 100ms (adjust as needed)
                }

                // Wait 1 seconde
                await Task.Delay(1000);
                Victory();
            };

            _enemySystem.SetEntityFactory(_entityFactory);
            _enemySystem.SetEntityToFollow(_playerEntity.Id);
            _enemySystem.SetCamera(_camera);
            dropIndicatorSystem.SetEntityToFollow(_playerEntity.Id);
            dropIndicatorSystem.SetCamera(_camera);

            _spawnSystem.SetEntityFactory(_entityFactory);
            _spawnSystem.SetCamera(_camera);

            _xpOrbSystem.SetEntityToFollow(_playerEntity.Id);

            weaponSystem.SetEntityFactory(_entityFactory);

            _physicsSimulation.Initialize(this, _world, _playerEntity.Id);

            EnemyComponent.TakeDamageDuration = Game.GetGameData().TakeDamage.TakeDamageDuration;
            EnemyComponent.TakeDamageDeathDuration = Game.GetGameData().TakeDamage.TakeDamageDeathDuration;
            EnemyComponent.TakeDamageColorR = Game.GetGameData().TakeDamage.TakeDamageColorR;
            EnemyComponent.TakeDamageColorG = Game.GetGameData().TakeDamage.TakeDamageColorG;
            EnemyComponent.TakeDamageColorB = Game.GetGameData().TakeDamage.TakeDamageColorB;

            PlayerComponent.TakeDamageDuration = _player.TakeDamageDuration;
            PlayerComponent.TakeDamageColorR = _player.TakeDamageColorR;
            PlayerComponent.TakeDamageColorG = _player.TakeDamageColorG;
            PlayerComponent.TakeDamageColorB = _player.TakeDamageColorB;

            PlayerComponent.TakeDamageColorShieldR = _player.TakeDamageColorShieldR;
            PlayerComponent.TakeDamageColorShieldG = _player.TakeDamageColorShieldG;
            PlayerComponent.TakeDamageColorShieldB = _player.TakeDamageColorShieldB;

            // Set upgrade perks
            var perkManager = _playerEntity.Get<PerkComponentManager>();
            foreach (var item in Game.GetSavedData().UnlockedUpgradePerksId)
            {
                if (Game.GetGameData().PerksDictionary.TryGetValue(item, out var perkData))
                {
                    if (perkData.FirstLevel)
                    {
                        // Find the active evolution
                        var perkEvolutionData = perkData;
                        while (perkEvolutionData.EvolutionPerkId != null)
                        {
                            // Check if the current evolution is unlocked
                            if (Game.GetSavedData().UnlockedUpgradePerksId.Contains(perkEvolutionData.StringId))
                            {
                                if (perkEvolutionData.EvolutionPerkId == null || perkEvolutionData.EvolutionPerkId == string.Empty)
                                    break;

                                // Find the next evolution data
                                var tempPerkEvolutionData = Game.GetGameData().PerksDictionary.GetValueOrDefault(perkEvolutionData.EvolutionPerkId);

                                // Break the loop if the next evolution does not exist
                                if (tempPerkEvolutionData == null)
                                    break;

                                // Check if the next evolution is unlocked
                                if (Game.GetSavedData().UnlockedUpgradePerksId.Contains(tempPerkEvolutionData.StringId))
                                    perkEvolutionData = tempPerkEvolutionData;
                                else
                                    break;
                            }
                            else
                                break;
                        }

                        // Attach the active evolution to the perk manager
                        perkManager.Attach(new PerkComponent { Data = perkEvolutionData });
                    }
                }
            }

            // Add difficulty perk
            if (Game.GetSavedData().Difficulty != string.Empty && Game.GetSavedData().Difficulty.Length > 0)
            {
                var difficultyData = Game.GetGameData().DifficultiesDictionary.GetValueOrDefault(Game.GetSavedData().Difficulty);
                if (difficultyData != null)
                {
                    var perkData = Game.GetGameData().PerksDictionary.GetValueOrDefault(difficultyData.Perk);
                    if (perkData != null)
                        perkManager.Attach(new PerkComponent { Data = perkData });
                }
            }

            // Pick the next rewards in a Task in advance
            _pickRandomRewardsTask = Task.Run(() => _levelUp.PickRandomRewards());

            // Load props
            ResourceManager.GetInstance().LoadTexture2D(_contentManager, GraphicsDevice, ResourceManager.BLOOD_DECAL);
            ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, ResourceManager.IMPACT_EFFECT);

            ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, ResourceManager.XP_ANIM_TEXTURE);
            ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, ResourceManager.BIG_XP_ANIM_TEXTURE);
            ResourceManager.GetInstance().LoadSoundEffect(_contentManager, ResourceManager.XP_SOUND);

            ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, ResourceManager.DEFAULT_EXPLOSION_TEXTURE);
            ResourceManager.GetInstance().LoadTexture2D(_contentManager, GraphicsDevice, ResourceManager.DEFAULT_EXPLOSION_CRATER_TEXTURE);

            ResourceManager.GetInstance().LoadSoundEffect(_contentManager, ResourceManager.LEVEL_UP_SOUND);
            ResourceManager.GetInstance().LoadSoundEffect(_contentManager, ResourceManager.ENEMY_HURT_SOUND);

            // Player data
            if (_player.HurtBloodSprite != null)
                ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, _player.HurtBloodSprite);
            if (_player.ShieldHurtSound != null)
                ResourceManager.GetInstance().LoadSoundEffect(_contentManager, _player.ShieldHurtSound);
            if (_player.HurtSound != null)
                ResourceManager.GetInstance().LoadSoundEffect(_contentManager, _player.HurtSound);

            // Load enemies
            List<string> enemiesId = new List<string>();
            _level.GetScene().Waves.ForEach(x =>
            {
                x.Enemies.ForEach(y =>
                {
                    if (!enemiesId.Contains(y.EnemyStringId))
                        enemiesId.Add(y.EnemyStringId);
                });
            });

            enemiesId.ForEach(x =>
            {
                var temp = GetGame().GetGameData().EnemiesDictionary[x];
                if (temp.Sprites != null)
                    temp.Sprites.ForEach(y => ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, y));
            });

            // Load all weapons
            GetGame().GetGameData().Weapons.ForEach(x =>
            {
                if (Path.GetExtension(x.EffectSprite) == ".png")
                    ResourceManager.GetInstance().LoadTexture2D(_contentManager, GraphicsDevice, x.EffectSprite);
                else
                    ResourceManager.GetInstance().LoadAnimatedSprite(_contentManager, GraphicsDevice, x.EffectSprite);

                if (x.Sounds != null)
                    x.Sounds.ForEach(y => ResourceManager.GetInstance().LoadSoundEffect(_contentManager, y));
            });

            // Load the HUD
            GetGame().GetWebView().Pause = () =>
            {
                OpenPause();
            };
            GetGame().GetWebView().Resume = () =>
            {
                ClosePause();
            };
            GetGame().GetWebView().Exit = () => 
            {
                if (!_gameOverVictory.IsOpen())
                {
                    // Save kills before exiting
                    Game.GetGamePlatformAPI()?.IncreaseKill(GetKills());
                    Game.GetGamePlatformAPI()?.IncreaseMeleeKill(GetMeleeKills());
                }
            };
            Game.GetWebView().SkipLevelUp = () =>
            {
                SetIsPaused(false);
                _isOverlayOpen = false;

                // Pick for the next time
                _pickRandomRewardsTask = Task.Run(() => _levelUp.PickRandomRewards());
            };
            Game.GetWebView().GetRewardLevelUp = (int id) =>
            {
                try
                {
                    _levelUp.GiveWeaponOrPerk(id);

                    // Update HUD loadout
                    Game.GetWebView().SendLoadout(_loadout.Generate());

                    // Pick for the next time
                    _pickRandomRewardsTask = Task.Run(() => _levelUp.PickRandomRewards());
                }
                catch (Exception)
                {
                    // Ignore and try next time 
                }

                SetIsPaused(false);
                _isOverlayOpen = false;
            };
            Game.GetWebView().ForceUpdateHUD = () =>
            {
                var shieldComponent = _playerEntity.Get<ShieldComponent>();
                var levelComponent = _playerEntity.Get<LevelComponent>();

                GetGame().GetWebView().SendLevel(levelComponent.Level);
                GetGame().GetWebView().SendXP(levelComponent.Ratio * 100);
                GetGame().GetWebView().SendShield(shieldComponent.ShieldRatio);
                GetGame().GetWebView().SendOvershield(shieldComponent.OvershieldRatio);
                GetGame().GetWebView().SendHealth(shieldComponent.Ratio);
                GetGame().GetWebView().SendLoadout(_loadout.Generate());

                if (_playerComponent.meleeTimer != 0)
                    GetGame().GetWebView().SendMelee((int)(_playerComponent.meleeTimer / _playerComponent.meleeDuration * 100));
                else
                    GetGame().GetWebView().SendMelee(0);
            };

            // Virtual joystick
            GetGame().GetWebView().MovePlayer = playerSystem.SetVirtualJoystick;
            Game.GetWebView().GetPlayerData = () =>
            {
                PlayerData data = new PlayerData();
                data.HealthColor = "rgb(" + _player.TakeDamageColorR + "," + _player.TakeDamageColorG + "," + _player.TakeDamageColorB + ")";
                data.ShieldColor = "rgb(" + _player.TakeDamageColorShieldR + "," + _player.TakeDamageColorShieldG + "," + _player.TakeDamageColorShieldB + ")";
                data.OvershieldColor = "rgb(" + Game.GetGameData().Garbage.DropOvershieldColorR + "," + Game.GetGameData().Garbage.DropOvershieldColorG + "," + Game.GetGameData().Garbage.DropOvershieldColorB + ")";
                data.WeaponCursor = _player.WeaponCursor.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

                var json = JsonConvert.SerializeObject(data);
                return json;
            };

            // Go to the HUB webview
            Game.GetWebView().SendGoTo("/hud");
            _level.GetMusic()?.Play();
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public override void UnloadContent()
        {
            _level.Destroy();
            _contentManager.Dispose();
        }

        private void UpdateCamera()
        {
            // Get player position
            var playerPosition = _playerTransform.Position;

            // Get visible viewport size (in world units)
            var viewportAdapter = _camera.GetViewportAdapter();
            float viewWidth = viewportAdapter.VirtualWidth;
            float viewHeight = viewportAdapter.VirtualHeight;

            // Calculate desired top-left camera position
            Vector2 desiredPosition = playerPosition - new Vector2(viewWidth / 2f, viewHeight / 2f);

            // Clamp camera position so it doesn't go outside map bounds
            float clampedX = MathHelper.Clamp(desiredPosition.X, 0, _cachedMapWidth - viewWidth);
            float clampedY = MathHelper.Clamp(desiredPosition.Y, 0, _cachedMapHeight - viewHeight);

            _camera.Position = new Vector2(clampedX, clampedY);
            _camera.UpdateRealCenter(Config.REAL_VIRTUAL_WIDTH, Config.REAL_VIRTUAL_HEIGHT);

            // Convert to screen-pixel coordinates for HUD
            var screenPixelPos = WorldToScreen(playerPosition, _camera);
            Game.GetWebView().SendPlayerScreenPosition(screenPixelPos.X, screenPixelPos.Y, viewportAdapter.VirtualWidth, viewportAdapter.VirtualHeight);
            Game.GetWebView().SendPlayerOrientation(_playerComponent.OrientationAngle);

            _bossSystem.SetViewSize(viewportAdapter.VirtualWidth, viewportAdapter.VirtualHeight);
        }

        public static Vector2 WorldToScreen(Vector2 worldPosition, OrthographicCamera camera)
        {
            var viewMatrix = camera.GetViewMatrix();

            // Transform world to virtual screen coordinates
            Vector2 virtualScreenPos = Vector2.Transform(worldPosition, viewMatrix);

            Vector2 screenPixelPos = new Vector2(virtualScreenPos.X, virtualScreenPos.Y);
            return screenPixelPos;
        }

        public override void Update(GameTime gameTime)
        {
            // Detect if the game lost focus (Android and iOS only)
            if (!Global.IsActive)
            {
                if (_isPaused.Value == false)
                {
                    SetIsPaused(true);
                    GetGame().GetWebView().SendPause();
                    _level.GetMusic()?.Pause();
                }

                Global.IsActive = true;
            }

#if TOOLKIT && TOOLKIT_GAME
            _debugOverlay.Update();
#endif

            if (!_isPaused.Value)
            {
                _gameDuration += gameTime.ElapsedGameTime.TotalMilliseconds;

                // Check if the 30-second window for changing TimeScale has expired
                if (_canChangeTimeScale && _gameDuration >= 30000.00)
                {
                    _canChangeTimeScale = false;
                    _finalTimeScale = _settingsManager.GetSettings().TimeScale; // Save the final TimeScale
                }

                // Efficient "MM:SS" formatting without allocations
                int totalMilliseconds = (int)_gameDuration;
                int totalSeconds = totalMilliseconds / 1000;
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                string timerStr = $"{minutes:D2}:{seconds:D2}";

                Game.GetWebView().SendTimer(timerStr);

                // Scale elapsed time
                double timeScale = _settingsManager.GetSettings().TimeScale;
                TimeSpan scaledElapsed = TimeSpan.FromTicks((long)(gameTime.ElapsedGameTime.Ticks * timeScale));

                _scaledGameTime = new GameTime(gameTime.TotalGameTime, scaledElapsed);

                _entityFactory.Update();
                _physicsSimulation.Update(_scaledGameTime);

                _world.Update(_scaledGameTime);
                _globalRenderer.UpdateOrder();

                _level.Update(_scaledGameTime);

                // Send player melee percentage
                if (_playerComponent.meleeTimer != 0)
                    GetGame().GetWebView().SendMelee((int)(_playerComponent.meleeTimer / _playerComponent.meleeDuration * 100));
                else
                    GetGame().GetWebView().SendMelee(0);
            }

            // Inputs
            _keyboardStateExtended = KeyboardExtended.GetState();
            _gamePadStateExtended = GamePadExtended.GetState();

            // Pause
            if (_keyboardStateExtended.WasKeyPressed(Keys.Escape)
                || _gamePadStateExtended.WasKeyPressed(Buttons.Start)
                || _gamePadStateExtended.WasKeyPressed(Buttons.Back))
            {
                if (_isPauseOpen == false)
                    OpenPause();
                else
                    ClosePause();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            Game.PreDraw();

            UpdateCamera();

            _level.Draw(_scaledGameTime, _camera);
            _world.Draw(_scaledGameTime);

            Game.PostDraw(_spriteBatch);

#if TOOLKIT && TOOLKIT_GAME
            // Debug interface with ImGui
            _debugOverlay.Draw(gameTime, Game.GraphicsDevice, _world, Game,
                _playerEntity, _entityFactory, _isPaused, _level, _enemySystem.GetNumberOfEnemies(),
                _levelId, _gameDuration, _camera);
#endif

            _gameOverVictory.Update();
        }

        public void StartVictory()
        {
            _spawnSystem.SceneEnding();
        }

        public void Victory()
        {
            _isOverlayOpen = true;
            SetIsPaused(true);

            var music = _level.GetMusic();
            music?.Pause();

            _gameOverVictory.OpenVictory();
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "InGameVictory");
            EndLevelAnalytics(true);
        }

        public void GameOver()
        {
            _isOverlayOpen = true;
            SetIsPaused(true);

            var music = _level.GetMusic();
            music?.Pause();

            _gameOverVictory.OpenGameOver();
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "InGameGameOver");
            EndLevelAnalytics(false);
        }

        private void EndLevelAnalytics(bool victory, string eventName = "game_end")
        {
            var levelComponent = _playerEntity.Get<LevelComponent>();
            var weaponsComponent = _playerEntity.Get<WeaponComponentManager>();
            var perksComponent = _playerEntity.Get<PerkComponentManager>();
            AnalyticsManager.GetInstance().TrackEvent(eventName, new Dictionary<string, object>
            {
                { "victory", victory },
                { "level_name", _level.GetScene().Name },
                { "level_id", _level.GetScene().StringId },
                {
                    "difficulty_name",
                    Game.GetGameData().DifficultiesDictionary.GetValueOrDefault(Game.GetSavedData().Difficulty)?.Name ??
                    "Unknown"
                },
                { "difficulty_id", Game.GetSavedData().Difficulty },
                { "character_name", _player.Name },
                { "character_id", _player.StringId },
                { "rank", Game.GetSavedData().Rank },
                {
                    "rank_xp",
                    Game.GetGameData().Rank.DivideValue != 0 ? GetKills() / Game.GetGameData().Rank.DivideValue : 0
                },
                { "kills", GetKills() },
                { "duration", GetGameDuration() },
                { "score", _globalScore },
                { "in_game_level", levelComponent.Level },
                { "in_game_level_xp", levelComponent.Points },
                { "unlocked_weapons", weaponsComponent.All() },
                { "unlocked_perks", perksComponent.All() },
                { "unlocked_arsenal_global_perks", Game.GetSavedData().UnlockedUpgradePerksId }
            });
            _ = AnalyticsManager.GetInstance().PostBatchAsync();
        }

        public void CheckIfCanLevelUp()
        {
            var levelComponent = _playerEntity.Get<LevelComponent>();
            levelComponent.AddXP(0); // Add 0 XP to trigger the level up check
        }

        private void OpenPause()
        {
            if (_isOverlayOpen)
                return;

            SetIsPaused(true);
            GetGame().GetWebView().SendPause();
            _isPauseOpen = true;
            _level.GetMusic()?.Pause();
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "InGamePause");
        }

        private void ClosePause()
        {
            if (!_isOverlayOpen)
                SetIsPaused(false);

            GetGame().GetWebView().SendResume();
            _isPauseOpen = false;
            _level.GetMusic()?.Resume();
        }

        public bool IsPaused()
        {
            return _isPaused.Value;
        }

        public void SetIsPaused(bool isPaused)
        {
            if (isPaused)
                Game.GetWebView().Focus();

            _isPaused.Value = isPaused;
        }

        public GameData GetGameData()
        {
            return Game.GetGameData();
        }

        public GameMain GetGame()
        {
            return Game;
        }

        public EntityFactory GetEntityFactory()
        {
            return _entityFactory;
        }

        public EnemySystem GetEnemySystem()
        {
            return _enemySystem;
        }

        public World GetWorld()
        {
            return _world;
        }

        public PhysicsSimulation GetPhysicsSimulation()
        {
            return _physicsSimulation;
        }

        public string GetLevelId()
        {
            return _levelId;
        }

        public Level GetLevel()
        {
            return _level;
        }

        public int GetKills()
        {
            return _enemySystem.GetNumberOfKill();
        }

        public int GetMeleeKills()
        {
            return _enemySystem.GetNumberOfKillMelee();
        }

        public ulong GetScore()
        {
            return _globalScore;
        }

        public double GetGameDuration()
        {
            return _gameDuration;
        }

        public BitmapFont GetDefaultBitmapFont()
        {
            return _defaultBitmapFont;
        }

        public void AddToScore(ulong value)
        {
            _globalScore += value;
            Game.GetWebView().SendScore(_globalScore);
        }

        public Player GetPlayerData()
        {
            return _player;
        }

        public Entity GetPlayerEntity()
        {
            return _playerEntity;
        }

        public OrthographicCamera GetCamera()
        {
            return _camera;
        }

        public ContentManager GetContentManager()
        {
            return _contentManager;
        }

        public Loadout GetLoadout()
        {
            return _loadout;
        }
        public float GetFinalTimeScale()
        {
            return _finalTimeScale;
        }

        public int PlayerWeaponCount()
        {
            return _weaponCount;
        }

        public bool IsFinished()
        {
            return _gameIsFinished;
        }
    }
}
