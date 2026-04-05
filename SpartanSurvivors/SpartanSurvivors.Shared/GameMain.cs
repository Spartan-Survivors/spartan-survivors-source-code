using BathrobeCore.Audio;
using BathrobeCore.Helpers;
using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Screens;
using SpartanSurvivors.Shared.Screens.Transitions;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared
{
    public class GameMain : GameBase
    {
        private ScreenManagerExtended _screenManager;
        private PlaySoundManager _playSoundManager;
        private Dispatcher _mainThreadDispatcher = new Dispatcher();

        private SpriteBatch _uiSpriteBatch;

        private Helpers.SaveData.Data _savedData = new Helpers.SaveData.Data();
        private string _gameDataPath = "Content/Game.xml";
        private string _contentRoot = "Content/";
        private GameData _gameData;

        private readonly GamePlatformAPI _gamePlatformAPI;
        private readonly string _autoStartLevelId;

        private Music _menuBackgroundMusic;
        private bool _firstLoop = true;

        public GameMain()
        {
            Init();
        }

        public GameMain(SSWebView? webView, GamePlatformAPI? gamePlatformAPI = null, string gameDataPath = "Content/Game.xml", string contentRoot = "Content/", string autoStartLevelId = "", bool isLowRamDevice = false)
        {
            Global.IsLowRamDevice = isLowRamDevice;

            _autoStartLevelId = autoStartLevelId;
            _gameDataPath = gameDataPath;
            _contentRoot = contentRoot;

            _gamePlatformAPI = gamePlatformAPI;

            Init();

            if (webView != null)
                SetWebView(webView);
        }

        private void Init()
        {
            LoadGameData();
#if TOOLKIT_GAME
            if (Global.RenderInMobile)
            {
                Config.VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidth;
                Config.VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeight;
                Config.REAL_VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidth;
                Config.REAL_VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeight;
            }
            else
            {
                Config.VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidthDesktop;
                Config.VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeightDesktop;
                Config.REAL_VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidthDesktop;
                Config.REAL_VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeightDesktop;
            }
#else
#if ANDROID || IOS
            Config.VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidth;
            Config.VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeight;
            Config.REAL_VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidth;
            Config.REAL_VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeight;
#else
            Config.VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidthDesktop;
            Config.VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeightDesktop;
            Config.REAL_VIRTUAL_WIDTH = _gameData.Garbage.VirtualWidthDesktop;
            Config.REAL_VIRTUAL_HEIGHT = _gameData.Garbage.VirtualHeightDesktop;
#endif
#endif
            GameBaseInit();

            ResourceManager.GetInstance().ContentRoot = _contentRoot;
            Content.RootDirectory = _contentRoot;

            // Initialize input type based on platform and connected devices
#if ANDROID || IOS
    Global.InputType = InputType.Touch;
#else
            // Check if any gamepad is connected (PlayerIndex.One to PlayerIndex.Four)
            if (GamePad.GetState(PlayerIndex.One).IsConnected ||
                GamePad.GetState(PlayerIndex.Two).IsConnected ||
                GamePad.GetState(PlayerIndex.Three).IsConnected ||
                GamePad.GetState(PlayerIndex.Four).IsConnected)
            {
                Global.InputType = InputType.Gamepad;
            }
            else
            {
                Global.InputType = InputType.MouseAndKeyboard;
            }
#endif

            // Screen manager
            _screenManager = new ScreenManagerExtended();
            Components.Add(_screenManager);

            _playSoundManager = new PlaySoundManager();

            _savedData = Save.ReadToBinary();
            SettingsManager.GetInstance().LoadSettings();

            // Apply graphics
            GraphicsHelper.ApplyFullScreen(this, true);
            GraphicsHelper.UpdateFrameRateTarget(this);

            // Apply volume
            AudioMixer.GetInstance().MasterVolume = SettingsManager.GetInstance().GetSettings().Volume / 100.0f;
            AudioMixer.GetInstance().SoundVolume = SettingsManager.GetInstance().GetSettings().SoundVolume / 100.0f;
            AudioMixer.GetInstance().MusicVolume = SettingsManager.GetInstance().GetSettings().MusicVolume / 100.0f;

            ApplyGlobalVariables();
            AnalyticsManager.GetInstance().TrackEvent("app_started");
        }

        public void SetWebView(SSWebView webView)
        {
            _webView = webView;

            _webView.LoadScene = (string path, string param) =>
            {
                _mainThreadDispatcher.Invoke(() =>
                {
                    switch (path)
                    {
                        case "MainMenu":
                            LoadMainMenu();
                            break;
                        case "Levels":
                            LoadLevelsMenu();
                            break;
                        case "Difficulties":
                            LoadDifficultiesScreen();
                            break;
                        case "Characters":
                            LoadCharactersScreen();
                            break;
                        case "InGame":
                            LoadInGame(param);
                            break;
                        case "Career":
                            LoadCareerScreen();
                            break;
                        case "Upgrades":
                            LoadUpgradesScreen();
                            break;
                        case "Credits":
                            LoadCreditsScreen();
                            break;
                        case "CustomGame":
                            LoadCustomGameScreen();
                            break;
                    }
                });
            };

            _webView.PlaySound = _playSoundManager.Play;

            _webView.SetDifficulty = (string id) =>
            {
                _savedData.Difficulty = id;
                Save.SaveToBinary(_savedData);
            };

            _webView.SetPlayer = (string id) =>
            {
                _savedData.Player = id;
                Save.SaveToBinary(_savedData);
            };

            _webView.GetSettings = () =>
            {
                var settings = SettingsManager.GetInstance().GetSettings();
                return JsonConvert.SerializeObject(new SaveUIData(settings.Volume, settings.SoundVolume, settings.MusicVolume, settings.TimeScale, (int)settings.KeyboardLayout, settings.Fullscreen, settings.IsCustomCursorEnabled));
            };

            _webView.ResetSave = () =>
            {
                var newData = new Helpers.SaveData.Data();
                _savedData = newData;
                Save.SaveToBinary(_savedData);
                LoadMainMenu();
            };

            _webView.GetUsername = () =>
            {
                return _savedData.PlayerName;
            };

            _webView.SaveVolumeSettings = (int volume) =>
            {
                SettingsManager.GetInstance().GetSettings().Volume = volume;
                SettingsManager.GetInstance().SaveSettings();

                // Update volume
                AudioMixer.GetInstance().MasterVolume = volume / 100.0f;
            };

            _webView.SaveSoundVolumeSettings = (int volume) =>
            {
                SettingsManager.GetInstance().GetSettings().SoundVolume = volume;
                SettingsManager.GetInstance().SaveSettings();

                // Update volume
                AudioMixer.GetInstance().SoundVolume = volume / 100.0f;
            };

            _webView.SaveMusicVolumeSettings = (int volume) =>
            {
                SettingsManager.GetInstance().GetSettings().MusicVolume = volume;
                SettingsManager.GetInstance().SaveSettings();

                // Update volume
                AudioMixer.GetInstance().MusicVolume = volume / 100.0f;
            };

            _webView.SaveTimeScaleSettings = (float timeScale) =>
            {
                SettingsManager.GetInstance().GetSettings().TimeScale = timeScale;
                SettingsManager.GetInstance().SaveSettings();
            };

            _webView.SaveKeyboardLayoutSettings = (int keyboardLayout) =>
            {
                SettingsManager.GetInstance().GetSettings().KeyboardLayout = (KeyboardLayout)keyboardLayout;
                SettingsManager.GetInstance().SaveSettings();

                KeyboardUpdateLayout();
            };

            _webView.SaveFullscreenSettings = (bool fullscreen) =>
            {
                SettingsManager.GetInstance().GetSettings().Fullscreen = fullscreen;
                SettingsManager.GetInstance().SaveSettings();

                GraphicsHelper.ApplyFullScreen(this);
            };

            _webView.SaveCustomCursorSettings = (bool value) =>
            {
                SettingsManager.GetInstance().GetSettings().IsCustomCursorEnabled = value;
                SettingsManager.GetInstance().SaveSettings();
            };

            _webView.SaveCustomGame = (bool customGameEnabled, int customGameWeapon, int customGamePerk, int customGameShield, int customGameSpeed, bool customGameLevelUpAuto, bool customGameEndless, int customGameEndlessPowerCycle) =>
            {
                _savedData.CustomGameEnabled = customGameEnabled;
                _savedData.CustomGameWeapon = customGameWeapon;
                _savedData.CustomGamePerk = customGamePerk;
                _savedData.CustomGameShield = customGameShield;
                _savedData.CustomGameSpeed = customGameSpeed;
                _savedData.CustomGameLevelUpAuto = customGameLevelUpAuto;
                _savedData.CustomGameEndless = customGameEndless;
                _savedData.CustomGameEndlessPowerCycle = customGameEndlessPowerCycle;
                Save.SaveToBinary(_savedData);
            };

            _webView.SetCursorVisibility = (bool isVisible) =>
            {
                _mainThreadDispatcher.Invoke(() =>
                {
                    IsMouseVisible = isVisible;
                });
            };

            _webView.CloseGame = () => { Exit(); };

            _webView.Load("Content/UI/index.html");
        }

        public void ApplyGlobalVariables()
        {
            ResourceManager.GAMEPAD_AIMING_DEAD_ZONE = GetGameData().Garbage.GamepadAimingDeadZone;

            ResourceManager.MENU_MUSIC = GetGameData().Garbage.MenuMusic;
            ResourceManager.BUTTON_SOUND = GetGameData().Garbage.ButtonSound;
            ResourceManager.IMPACT_EFFECT = GetGameData().Garbage.ImpactEffect;
            ResourceManager.XP_ANIM_TEXTURE = GetGameData().Garbage.XpAnimTexture;
            ResourceManager.BIG_XP_ANIM_TEXTURE = GetGameData().Garbage.BigXpAnimTexture;

            ResourceManager.LEVEL_UP_SOUND = GetGameData().Garbage.LevelUpSound;
            if (ResourceManager.LEVEL_UP_SOUND == string.Empty) ResourceManager.LEVEL_UP_SOUND = "undefinedLevelUpSound.mp3";

            ResourceManager.RANK_UP_SOUND = GetGameData().Garbage.RankUpSound;
            ResourceManager.VICTORY_SOUND = GetGameData().Garbage.VictorySound;
            ResourceManager.GAME_OVER_SOUND = GetGameData().Garbage.GameOverSound;

            ResourceManager.XP_SOUND = GetGameData().Garbage.XpSound;
            if (ResourceManager.XP_SOUND == string.Empty) ResourceManager.XP_SOUND = "undefinedXPSound.mp3";

            ResourceManager.XP_INITIAL_STEP = GetGameData().Garbage.XpInitialStep;
            ResourceManager.XP_MULTIPLICATOR = GetGameData().Garbage.XpMultiplicator;

            ResourceManager.GAMEPAD_DEAD_ZONE = GetGameData().Garbage.GamepadDeadZone;

            ResourceManager.DEFAULT_EXPLOSION_TEXTURE = GetGameData().Garbage.DefaultExplosionTexture;
            ResourceManager.DEFAULT_EXPLOSION_CRATER_TEXTURE = GetGameData().Garbage.DefaultExplosionCraterTexture;
            ResourceManager.BLOOD_DECAL = GetGameData().Garbage.BloodDecal;
            ResourceManager.BLOOD_SPLASH = GetGameData().Garbage.BloodSplash;

            ResourceManager.ENEMY_HURT_SOUND = GetGameData().Garbage.EnemyHurtSound;
            if (ResourceManager.ENEMY_HURT_SOUND == string.Empty) ResourceManager.ENEMY_HURT_SOUND = "undefinedEnemyHurtSound.mp3";

            ResourceManager.ENEMY_DEATH_SOUND = GetGameData().Garbage.EnemyDeathSound;
            if (ResourceManager.ENEMY_DEATH_SOUND == string.Empty) ResourceManager.ENEMY_DEATH_SOUND = "undefinedEnemyDeathSound.mp3";

            ResourceManager.SCORE_DURATION = GetGameData().Garbage.ScoreDuration;
            ResourceManager.SCORE_YOFFSET = GetGameData().Garbage.ScoreYOffset;
            ResourceManager.SCORE_SCALE = GetGameData().Garbage.ScoreScale;
            ResourceManager.SCORE_COLOR_R = GetGameData().Garbage.ScoreColorR;
            ResourceManager.SCORE_COLOR_G = GetGameData().Garbage.ScoreColorG;
            ResourceManager.SCORE_COLOR_B = GetGameData().Garbage.ScoreColorB;

            ResourceManager.XP_MAXIMUM_ORB = GetGameData().Garbage.XPMaximumOrb;
            ResourceManager.XP_TIMER_ORB = GetGameData().Garbage.XPTimerOrb;

            ResourceManager.RESPAWN_MAXIMUM = GetGameData().Garbage.RespawnMaximum;
            ResourceManager.RESPAWN_TOTAL_ACTIVATION = GetGameData().Garbage.RespawnActivationThreshold;
            ResourceManager.RESPAWN_TIMER = GetGameData().Garbage.RespawnTimer;

            ResourceManager.DECAL_DURATION = GetGameData().Garbage.DecalDuration;
            ResourceManager.DECAL_DURATION_LOW_END = GetGameData().Garbage.DecalDurationLowRamDevice;

            ResourceManager.MIXER = new float[(int)Mixer.Count];
            ResourceManager.MIXER[(int)Mixer.MusicMenu] = GetGameData().Garbage.MixerMusicMenu;
            ResourceManager.MIXER[(int)Mixer.MusicScene] = GetGameData().Garbage.MixerMusicScene;
            ResourceManager.MIXER[(int)Mixer.UI] = GetGameData().Garbage.MixerUI;
            ResourceManager.MIXER[(int)Mixer.WeaponMain] = GetGameData().Garbage.MixerWeaponMain;
            ResourceManager.MIXER[(int)Mixer.WeaponAdditional] = GetGameData().Garbage.MixerWeaponAdditional;

            ResourceManager.MAXIMUM_XP = GetGameData().Garbage.MaximumXP;
            ResourceManager.FORCE_XP_MERGE = GetGameData().Garbage.ForceXPMergeLimit;

            ResourceManager.DROP_DAMAGE_BOOST_VALUE = GetGameData().Garbage.DropDamageValue;
            ResourceManager.DROP_DAMAGE_BOOST_DURATION = GetGameData().Garbage.DropDamageDuration;
            ResourceManager.DROP_DAMAGE_BOOST_R = GetGameData().Garbage.DropDamageColorR;
            ResourceManager.DROP_DAMAGE_BOOST_G = GetGameData().Garbage.DropDamageColorG;
            ResourceManager.DROP_DAMAGE_BOOST_B = GetGameData().Garbage.DropDamageColorB;
            ResourceManager.DROP_DAMAGE_BOOST_A = GetGameData().Garbage.DropDamageColorA;

            ResourceManager.DROP_SPEED_BOOST_VALUE = GetGameData().Garbage.DropSpeedValue;
            ResourceManager.DROP_SPEED_BOOST_DURATION = GetGameData().Garbage.DropSpeedDuration;
            ResourceManager.DROP_SPEED_BOOST_R = GetGameData().Garbage.DropSpeedColorR;
            ResourceManager.DROP_SPEED_BOOST_G = GetGameData().Garbage.DropSpeedColorG;
            ResourceManager.DROP_SPEED_BOOST_B = GetGameData().Garbage.DropSpeedColorB;
            ResourceManager.DROP_SPEED_BOOST_A = GetGameData().Garbage.DropSpeedColorA;

            ResourceManager.DROP_OVERSHIELD_VALUE = GetGameData().Garbage.DropOvershieldValue;
            ResourceManager.DROP_OVERSHIELD_DECAY = GetGameData().Garbage.DropOvershieldDecay;
            ResourceManager.DROP_OVERSHIELD_TIMER = GetGameData().Garbage.DropOvershieldTimer;

            KeyboardUpdateLayout();
        }

        public void ResetAnalyticsSessionId()
        {
            AnalyticsManager.GetInstance().NewSessionId();
        }

        protected override void LoadContent()
        {
            // Setup Singleton
            ResourceManager.GetInstance().Initialize(GraphicsDevice);

            // Load default sounds
            _playSoundManager.LoadContent(Content);

            if (_menuBackgroundMusic == null)
                _menuBackgroundMusic = AudioMixer.GetInstance().CreateMusic(Content, ResourceManager.MENU_MUSIC, ResourceManager.MIXER[(int)Mixer.MusicMenu]);

            _menuBackgroundMusic.IsRepeating(true);
            _menuBackgroundMusic.Play();

            if (_autoStartLevelId != null && _autoStartLevelId.Length > 0)
            {
                var savedData = GetSavedData();
                string cursorPath = GetGameData().Garbage.CustomCursor.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
                bool isCustomCursorEnabled = SettingsManager.GetInstance().GetSettings().IsCustomCursorEnabled;
                GetWebView().SendInit(isCustomCursorEnabled, cursorPath, savedData.CustomGameEnabled, false, (int)Global.InputType, savedData.CurrentLevel, GetGameData().Scenes.Where(x => x.Draft == false).ToList().Count);

                LoadInGame(_autoStartLevelId);
            }
            else
                LoadSplashScreen();


            // Update username from platform API
            if (_gamePlatformAPI != null && GetSavedData().PlayerName == String.Empty)
            {
                var playerName = _gamePlatformAPI?.GetUsername() ?? "";
                if (playerName.Length > 18)
                    playerName = playerName.Substring(0, 18);

                GetSavedData().PlayerName = playerName;
                Save.SaveToBinary(GetSavedData());
            }

#if RELEASE
            (System.Windows.Forms.Form.FromHandle(Window.Handle) as System.Windows.Forms.Form).Controls.RemoveByKey("PurpleBlocker");
#endif
        }

        public void LoadSplashScreen()
        {
            _screenManager.LoadScreen(new SplashScreen(this));
        }

        public void LoadMainMenu()
        {
            _screenManager.LoadScreen(new MainScreen(this));
        }

        public void LoadLevelsMenu()
        {
            if (_menuBackgroundMusic != null)
                _menuBackgroundMusic.Play();

            _screenManager.LoadScreen(new LevelsScreen(this));
        }

        public void LoadDifficultiesScreen()
        {
            _screenManager.LoadScreen(new DifficultiesScreen(this));
        }

        public void LoadCharactersScreen()
        {
            _screenManager.LoadScreen(new CharactersScreen(this));
        }

        public void LoadCareerScreen()
        {
            _screenManager.LoadScreen(new CareerScreen(this));
        }

        public void LoadUpgradesScreen()
        {
            _screenManager.LoadScreen(new UpgradesScreen(this));
        }

        public void LoadCreditsScreen()
        {
            _screenManager.LoadScreen(new CreditsScreen(this));
        }

        public void LoadCustomGameScreen()
        {
            _screenManager.LoadScreen(new CustomGameScreen(this));
        }

        public void LoadInGame(string levelId)
        {
            if (_menuBackgroundMusic != null)
                _menuBackgroundMusic.Stop();

            _screenManager.SetInTransition(true);
            Task.Run(() => _screenManager.LoadScreenAsync(new InGameScreen(this, levelId), new LoadingTransition(this, GraphicsDevice)));
        }

        protected override void Update(GameTime gameTime)
        {
            // Dispatch actions
            _gamePlatformAPI?.Update();
            _mainThreadDispatcher.WorkLoop();

            // Fullscreen
            if (KeyboardExtended.GetState().WasKeyReleased(Keys.F11))
            {
                GraphicsDeviceManager.IsFullScreen = !GraphicsDeviceManager.IsFullScreen;
                GraphicsDeviceManager.ApplyChanges();
            }

            // Update input type based on user activity
            if (KeyboardExtended.GetState().GetPressedKeys().Length > 0 || MouseExtended.GetState().DeltaPosition != Point.Zero)
            {
                Global.InputType = InputType.MouseAndKeyboard;
            }
            else if (TouchPanel.GetState().Count > 0)
            {
                Global.InputType = InputType.Touch;
            }
#if !(IOS)
            else if (GamePadExtended.GetState().ThumbSticks().Left != Vector2.Zero
                || GamePadExtended.GetState().ThumbSticks().Right != Vector2.Zero
                || GamePadExtended.GetState().DPad().Up == ButtonState.Pressed
                || GamePadExtended.GetState().DPad().Down == ButtonState.Pressed
                || GamePadExtended.GetState().DPad().Left == ButtonState.Pressed
                || GamePadExtended.GetState().DPad().Right == ButtonState.Pressed
                || GamePadExtended.GetState().WasKeyPressed(Buttons.A)
                || GamePadExtended.GetState().WasKeyPressed(Buttons.B))
            {
                Global.InputType = InputType.Gamepad;
            }
#endif

            // Update
            _webView?.Update(this);
            _screenManager.Update(gameTime);

            KeyboardExtended.Update();
            MouseExtended.Update();
#if !(IOS)
            GamePadExtended.Update();
#endif
        }

        protected override void Draw(GameTime gameTime)
        {
            if (_firstLoop)
            {
                PreDraw();

                var spriteBatch = new SpriteBatch(GraphicsDevice);
                PostDraw(spriteBatch);

                _firstLoop = false;
            }

            _screenManager.Draw(gameTime);

            if (_webView != null)
            {
                var textureProp = _webView.GetType().GetProperty("WebViewTexture");
                if (textureProp != null)
                {
                    var texture = textureProp.GetValue(_webView) as Texture2D;
                    if (texture != null)
                    {
                        if (_uiSpriteBatch == null)
                            _uiSpriteBatch = new SpriteBatch(GraphicsDevice);

                        _uiSpriteBatch.Begin(blendState: BlendState.AlphaBlend);
                        _uiSpriteBatch.Draw(texture, Vector2.Zero, Color.White);
                        _uiSpriteBatch.End();
                    }
                }
            }
        }

        public void LoadGameData()
        {
            try
            {
                _gameData = GameData.Load(_gameDataPath);
                _gameData.InitDictionaries();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET FATAL ERROR: Can't load {_gameDataPath}. {ex.Message}");
                Environment.Exit(-1);
            }
        }

        public void SetIsActive(bool isActive)
        {
            Global.IsActive = isActive;
        }

        public Helpers.SaveData.Data GetSavedData()
        {
            return _savedData;
        }

        public GameData GetGameData()
        {
            return _gameData;
        }

        public GamePlatformAPI? GetGamePlatformAPI()
        {
            return _gamePlatformAPI;
        }

        public Dispatcher GetMainThreadDispatcher()
        {
            return _mainThreadDispatcher;
        }

        private void KeyboardUpdateLayout()
        {
            switch (SettingsManager.GetInstance().GetSettings().KeyboardLayout)
            {
                case KeyboardLayout.AZERTY:
                    ResourceManager.UP_KEY = Keys.Z;
                    ResourceManager.DOWN_KEY = Keys.S;
                    ResourceManager.LEFT_KEY = Keys.Q;
                    ResourceManager.RIGHT_KEY = Keys.D;
                    break;
                default: // QWERTY
                    ResourceManager.UP_KEY = Keys.W;
                    ResourceManager.DOWN_KEY = Keys.S;
                    ResourceManager.LEFT_KEY = Keys.A;
                    ResourceManager.RIGHT_KEY = Keys.D;
                    break;
            }
        }
    }
}