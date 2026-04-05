using System;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Garbage : CustomViewModel, ICloneable
    {
        [DataMember(Name = "BigXpAnimTexture", Order = 0)]
        private string _bigXpAnimTexture;
        public string BigXpAnimTexture
        {
            get => _bigXpAnimTexture;
            set
            {
                SetPropertyValue(ref _bigXpAnimTexture, value, nameof(BigXpAnimTexture));
            }
        }

        [DataMember(Name = "BloodDecal", Order = 1)]
        private string _bloodDecal;
        public string BloodDecal
        {
            get => _bloodDecal;
            set
            {
                SetPropertyValue(ref _bloodDecal, value, nameof(BloodDecal));
            }
        }

        [DataMember(Name = "ButtonSound", Order = 2)]
        private string _buttonSound;
        public string ButtonSound
        {
            get => _buttonSound;
            set
            {
                SetPropertyValue(ref _buttonSound, value, nameof(ButtonSound));
            }
        }

        [DataMember(Name = "DefaultExplosionCraterTexture", Order = 3)]
        private string _defaultExplosionCraterTexture;
        public string DefaultExplosionCraterTexture
        {
            get => _defaultExplosionCraterTexture;
            set
            {
                SetPropertyValue(ref _defaultExplosionCraterTexture, value, nameof(DefaultExplosionCraterTexture));
            }
        }

        [DataMember(Name = "DefaultExplosionTexture", Order = 4)]
        private string _defaultExplosionTexture;
        public string DefaultExplosionTexture
        {
            get => _defaultExplosionTexture;
            set
            {
                SetPropertyValue(ref _defaultExplosionTexture, value, nameof(DefaultExplosionTexture));
            }
        }

        [DataMember(Name = "DefaultPlayerId", Order = 5)]
        private string _defaultPlayerId;
        public string DefaultPlayerId
        {
            get => _defaultPlayerId;
            set
            {
                SetPropertyValue(ref _defaultPlayerId, value, nameof(DefaultPlayerId));
            }
        }

        // Drop Fallout
        [DataMember(Name = "DropFalloutSound", Order = 6)]
        private string _dropFalloutSound;
        public string DropFalloutSound
        {
            get => _dropFalloutSound;
            set
            {
                SetPropertyValue(ref _dropFalloutSound, value, nameof(DropFalloutSound));
            }
        }

        [DataMember(Name = "DropFalloutSprite", Order = 7)]
        private string _dropFalloutSprite;
        public string DropFalloutSprite
        {
            get => _dropFalloutSprite;
            set
            {
                SetPropertyValue(ref _dropFalloutSprite, value, nameof(DropFalloutSprite));
            }
        }

        // Drop Health
        [DataMember(Name = "DropHealthSound", Order = 8)]
        private string _dropHealthSound;
        public string DropHealthSound
        {
            get => _dropHealthSound;
            set
            {
                SetPropertyValue(ref _dropHealthSound, value, nameof(DropHealthSound));
            }
        }

        [DataMember(Name = "DropHealthSprite", Order = 9)]
        private string _dropHealthSprite;
        public string DropHealthSprite
        {
            get => _dropHealthSprite;
            set
            {
                SetPropertyValue(ref _dropHealthSprite, value, nameof(DropHealthSprite));
            }
        }

        // Drop Level Up
        [DataMember(Name = "DropLevelUpSound", Order = 10)]
        private string _dropLevelUpSound;
        public string DropLevelUpSound
        {
            get => _dropLevelUpSound;
            set
            {
                SetPropertyValue(ref _dropLevelUpSound, value, nameof(DropLevelUpSound));
            }
        }

        [DataMember(Name = "DropLevelUpSprite", Order = 11)]
        private string _dropLevelUpSprite;
        public string DropLevelUpSprite
        {
            get => _dropLevelUpSprite;
            set
            {
                SetPropertyValue(ref _dropLevelUpSprite, value, nameof(DropLevelUpSprite));
            }
        }

        // Drop
        [DataMember(Name = "DropSpawnSound", Order = 12)]
        private string _dropSpawnSound;
        public string DropSpawnSound
        {
            get => _dropSpawnSound;
            set
            {
                SetPropertyValue(ref _dropSpawnSound, value, nameof(DropSpawnSound));
            }
        }

        // Drop Teleport
        [DataMember(Name = "DropTeleportSound", Order = 13)]
        private string _dropTeleportSound;
        public string DropTeleportSound
        {
            get => _dropTeleportSound;
            set
            {
                SetPropertyValue(ref _dropTeleportSound, value, nameof(DropTeleportSound));
            }
        }

        [DataMember(Name = "DropTeleportSprite", Order = 14)]
        private string _dropTeleportSprite;
        public string DropTeleportSprite
        {
            get => _dropTeleportSprite;
            set
            {
                SetPropertyValue(ref _dropTeleportSprite, value, nameof(DropTeleportSprite));
            }
        }

        // Drop Magnet
        [DataMember(Name = "DropMagnetSprite", Order = 59)]
        private string _dropMagnetSprite;
        public string DropMagnetSprite
        {
            get => _dropMagnetSprite;
            set
            {
                SetPropertyValue(ref _dropMagnetSprite, value, nameof(DropMagnetSprite));
            }
        }

        [DataMember(Name = "DropMagnetSound", Order = 60)]
        private string _dropMagnetSound;
        public string DropMagnetSound
        {
            get => _dropMagnetSound;
            set
            {
                SetPropertyValue(ref _dropMagnetSound, value, nameof(DropMagnetSound));
            }
        }

        // Drop Damage Boost
        [DataMember(Name = "DropDamageSprite", Order = 66)]
        private string _dropDamageSprite;
        public string DropDamageSprite
        {
            get => _dropDamageSprite;
            set
            {
                SetPropertyValue(ref _dropDamageSprite, value, nameof(DropDamageSprite));
            }
        }

        [DataMember(Name = "DropDamageSound", Order = 67)]
        private string _dropDamageSound;
        public string DropDamageSound
        {
            get => _dropDamageSound;
            set
            {
                SetPropertyValue(ref _dropDamageSound, value, nameof(DropDamageSound));
            }
        }

        [DataMember(Name = "DropDamageValue", Order = 68)]
        private int _dropDamageValue;
        public int DropDamageValue
        {
            get => _dropDamageValue;
            set
            {
                SetPropertyValue(ref _dropDamageValue, value, nameof(DropDamageValue));
            }
        }

        [DataMember(Name = "DropDamageDuration", Order = 69)]
        private float _dropDamageDuration;
        public float DropDamageDuration
        {
            get => _dropDamageDuration;
            set
            {
                SetPropertyValue(ref _dropDamageDuration, value, nameof(DropDamageDuration));
            }
        }

        [DataMember(Name = "DropDamageColorB", Order = 70)]
        private float _dropDamageColorB;
        public float DropDamageColorB
        {
            get => _dropDamageColorB;
            set
            {
                SetPropertyValue(ref _dropDamageColorB, value, nameof(DropDamageColorB));
            }
        }

        [DataMember(Name = "DropDamageColorG", Order = 71)]
        private float _dropDamageColorG;
        public float DropDamageColorG
        {
            get => _dropDamageColorG;
            set
            {
                SetPropertyValue(ref _dropDamageColorG, value, nameof(DropDamageColorG));
            }
        }

        [DataMember(Name = "DropDamageColorR", Order = 72)]
        private float _dropDamageColorR;
        public float DropDamageColorR
        {
            get => _dropDamageColorR;
            set
            {
                SetPropertyValue(ref _dropDamageColorR, value, nameof(DropDamageColorR));
            }
        }

        [DataMember(Name = "DropDamageColorA", Order = 73)]
        private float _dropDamageColorA;
        public float DropDamageColorA
        {
            get => _dropDamageColorA;
            set
            {
                SetPropertyValue(ref _dropDamageColorA, value, nameof(DropDamageColorA));
            }
        }

        // Drop Speed Boost
        [DataMember(Name = "DropSpeedSprite", Order = 74)]
        private string _dropSpeedSprite;
        public string DropSpeedSprite
        {
            get => _dropSpeedSprite;
            set
            {
                SetPropertyValue(ref _dropSpeedSprite, value, nameof(DropSpeedSprite));
            }
        }

        [DataMember(Name = "DropSpeedSound", Order = 75)]
        private string _dropSpeedSound;
        public string DropSpeedSound
        {
            get => _dropSpeedSound;
            set
            {
                SetPropertyValue(ref _dropSpeedSound, value, nameof(DropSpeedSound));
            }
        }

        [DataMember(Name = "DropSpeedValue", Order = 76)]
        private int _dropSpeedValue;
        public int DropSpeedValue
        {
            get => _dropSpeedValue;
            set
            {
                SetPropertyValue(ref _dropSpeedValue, value, nameof(DropSpeedValue));
            }
        }

        [DataMember(Name = "DropSpeedDuration", Order = 77)]
        private float _dropSpeedDuration;
        public float DropSpeedDuration
        {
            get => _dropSpeedDuration;
            set
            {
                SetPropertyValue(ref _dropSpeedDuration, value, nameof(DropSpeedDuration));
            }
        }

        [DataMember(Name = "DropSpeedColorB", Order = 78)]
        private float _dropSpeedColorB;
        public float DropSpeedColorB
        {
            get => _dropSpeedColorB;
            set
            {
                SetPropertyValue(ref _dropSpeedColorB, value, nameof(DropSpeedColorB));
            }
        }

        [DataMember(Name = "DropSpeedColorG", Order = 79)]
        private float _dropSpeedColorG;
        public float DropSpeedColorG
        {
            get => _dropSpeedColorG;
            set
            {
                SetPropertyValue(ref _dropSpeedColorG, value, nameof(DropSpeedColorG));
            }
        }

        [DataMember(Name = "DropSpeedColorR", Order = 80)]
        private float _dropSpeedColorR;
        public float DropSpeedColorR
        {
            get => _dropSpeedColorR;
            set
            {
                SetPropertyValue(ref _dropSpeedColorR, value, nameof(DropSpeedColorR));
            }
        }

        [DataMember(Name = "DropSpeedColorA", Order = 81)]
        private float _dropSpeedColorA;
        public float DropSpeedColorA
        {
            get => _dropDamageColorA;
            set
            {
                SetPropertyValue(ref _dropSpeedColorA, value, nameof(DropSpeedColorA));
            }
        }

        // Drop Overshield
        [DataMember(Name = "DropOvershieldSprite", Order = 82)]
        private string _dropOvershieldSprite;
        public string DropOvershieldSprite
        {
            get => _dropOvershieldSprite;
            set
            {
                SetPropertyValue(ref _dropOvershieldSprite, value, nameof(DropOvershieldSprite));
            }
        }

        [DataMember(Name = "DropOvershieldSound", Order = 83)]
        private string _dropOvershieldSound;
        public string DropOvershieldSound
        {
            get => _dropOvershieldSound;
            set
            {
                SetPropertyValue(ref _dropOvershieldSound, value, nameof(DropOvershieldSound));
            }
        }

        [DataMember(Name = "DropOvershieldValue", Order = 84)]
        private int _dropOvershieldSpeed;
        public int DropOvershieldValue
        {
            get => _dropOvershieldSpeed;
            set
            {
                SetPropertyValue(ref _dropOvershieldSpeed, value, nameof(DropOvershieldValue));
            }
        }

        [DataMember(Name = "DropOvershieldDecay", Order = 85)]
        private int _dropOvershieldDecay;
        public int DropOvershieldDecay
        {
            get => _dropOvershieldDecay;
            set
            {
                SetPropertyValue(ref _dropOvershieldDecay, value, nameof(DropOvershieldDecay));
            }
        }

        [DataMember(Name = "DropOvershieldTimer", Order = 86)]
        private int _dropOvershieldTimer;
        public int DropOvershieldTimer
        {
            get => _dropOvershieldTimer;
            set
            {
                SetPropertyValue(ref _dropOvershieldTimer, value, nameof(DropOvershieldTimer));
            }
        }

        [DataMember(Name = "DropOvershieldColorB", Order = 87)]
        private float _dropOvershieldColorB;
        public float DropOvershieldColorB
        {
            get => _dropOvershieldColorB;
            set
            {
                SetPropertyValue(ref _dropOvershieldColorB, value, nameof(DropOvershieldColorB));
            }
        }

        [DataMember(Name = "DropOvershieldColorG", Order = 88)]
        private float _dropOvershieldColorG;
        public float DropOvershieldColorG
        {
            get => _dropOvershieldColorG;
            set
            {
                SetPropertyValue(ref _dropOvershieldColorG, value, nameof(DropOvershieldColorG));
            }
        }

        [DataMember(Name = "DropOvershieldColorR", Order = 89)]
        private float _dropOvershieldColorR;
        public float DropOvershieldColorR
        {
            get => _dropOvershieldColorR;
            set
            {
                SetPropertyValue(ref _dropOvershieldColorR, value, nameof(DropOvershieldColorR));
            }
        }

        // Other
        [DataMember(Name = "EnemyHurtSound", Order = 15)]
        private string _enemyHurtSound;
        public string EnemyHurtSound
        {
            get => _enemyHurtSound;
            set
            {
                SetPropertyValue(ref _enemyHurtSound, value, nameof(EnemyHurtSound));
            }
        }

        [DataMember(Name = "GameOverSound", Order = 16)]
        private string _gameOverSound;
        public string GameOverSound
        {
            get => _gameOverSound;
            set
            {
                SetPropertyValue(ref _gameOverSound, value, nameof(GameOverSound));
            }
        }

        [DataMember(Name = "GamepadDeadZone", Order = 17)]
        private float _gamepadDeadZone;
        public float GamepadDeadZone
        {
            get => _gamepadDeadZone;
            set
            {
                SetPropertyValue(ref _gamepadDeadZone, value, nameof(GamepadDeadZone));
            }
        }

        [DataMember(Name = "ImpactEffect", Order = 18)]
        private string _impactEffect;
        public string ImpactEffect
        {
            get => _impactEffect;
            set
            {
                SetPropertyValue(ref _impactEffect, value, nameof(ImpactEffect));
            }
        }

        [DataMember(Name = "LevelUpSound", Order = 19)]
        private string _levelUpSound;
        public string LevelUpSound
        {
            get => _levelUpSound;
            set
            {
                SetPropertyValue(ref _levelUpSound, value, nameof(LevelUpSound));
            }
        }

        [DataMember(Name = "MenuMusic", Order = 20)]
        private string _menuMusic;
        public string MenuMusic
        {
            get => _menuMusic;
            set
            {
                SetPropertyValue(ref _menuMusic, value, nameof(MenuMusic));
            }
        }

        [DataMember(Name = "RankUpSound", Order = 21)]
        private string _rankUpSound;
        public string RankUpSound
        {
            get => _rankUpSound;
            set
            {
                SetPropertyValue(ref _rankUpSound, value, nameof(RankUpSound));
            }
        }

        [DataMember(Name = "RespawnActivationThreshold", Order = 22)]
        private int _respawnActivationThreshold;
        public int RespawnActivationThreshold
        {
            get => _respawnActivationThreshold;
            set
            {
                SetPropertyValue(ref _respawnActivationThreshold, value, nameof(RespawnActivationThreshold));
            }
        }

        [DataMember(Name = "RespawnMaximum", Order = 23)]
        private int _respawnMaximum;
        public int RespawnMaximum
        {
            get => _respawnMaximum;
            set
            {
                SetPropertyValue(ref _respawnMaximum, value, nameof(RespawnMaximum));
            }
        }

        [DataMember(Name = "RespawnTimer", Order = 24)]
        private float _respawnTimer;
        public float RespawnTimer
        {
            get => _respawnTimer;
            set
            {
                SetPropertyValue(ref _respawnTimer, value, nameof(RespawnTimer));
            }
        }

        [DataMember(Name = "ScoreColorB", Order = 25)]
        private float _scoreColorB;
        public float ScoreColorB
        {
            get => _scoreColorB;
            set
            {
                SetPropertyValue(ref _scoreColorB, value, nameof(ScoreColorB));
            }
        }

        [DataMember(Name = "ScoreColorG", Order = 26)]
        private float _scoreColorG;
        public float ScoreColorG
        {
            get => _scoreColorG;
            set
            {
                SetPropertyValue(ref _scoreColorG, value, nameof(ScoreColorG));
            }
        }

        [DataMember(Name = "ScoreColorR", Order = 27)]
        private float _scoreColorR;
        public float ScoreColorR
        {
            get => _scoreColorR;
            set
            {
                SetPropertyValue(ref _scoreColorR, value, nameof(ScoreColorR));
            }
        }

        [DataMember(Name = "ScoreDuration", Order = 28)]
        private float _scoreDuration;
        public float ScoreDuration
        {
            get => _scoreDuration;
            set
            {
                SetPropertyValue(ref _scoreDuration, value, nameof(ScoreDuration));
            }
        }

        [DataMember(Name = "ScoreScale", Order = 29)]
        private float _scoreScale;
        public float ScoreScale
        {
            get => _scoreScale;
            set
            {
                SetPropertyValue(ref _scoreScale, value, nameof(ScoreScale));
            }
        }

        [DataMember(Name = "ScoreYOffset", Order = 30)]
        private float _scoreYOffset;
        public float ScoreYOffset
        {
            get => _scoreYOffset;
            set
            {
                SetPropertyValue(ref _scoreYOffset, value, nameof(ScoreYOffset));
            }
        }

        [DataMember(Name = "VictorySound", Order = 31)]
        private string _victorySound;
        public string VictorySound
        {
            get => _victorySound;
            set
            {
                SetPropertyValue(ref _victorySound, value, nameof(VictorySound));
            }
        }

        [DataMember(Name = "XPMaximumOrb", Order = 32)]
        private int _xpMaximumOrb;
        public int XPMaximumOrb
        {
            get => _xpMaximumOrb;
            set
            {
                SetPropertyValue(ref _xpMaximumOrb, value, nameof(XPMaximumOrb));
            }
        }


        [DataMember(Name = "XPTimerOrb", Order = 33)]
        private float _xpTimerOrb;
        public float XPTimerOrb
        {
            get => _xpTimerOrb;
            set
            {
                SetPropertyValue(ref _xpTimerOrb, value, nameof(XPTimerOrb));
            }
        }

        [DataMember(Name = "XpAnimTexture", Order = 34)]
        private string _xpAnimTexture;
        public string XpAnimTexture
        {
            get => _xpAnimTexture;
            set
            {
                SetPropertyValue(ref _xpAnimTexture, value, nameof(XpAnimTexture));
            }
        }

        [DataMember(Name = "XpInitialStep", Order = 35)]
        private float _xpInitialStep;
        public float XpInitialStep
        {
            get => _xpInitialStep;
            set
            {
                SetPropertyValue(ref _xpInitialStep, value, nameof(XpInitialStep));
            }
        }

        [DataMember(Name = "XpMultiplicator", Order = 36)]
        private float _xpMultiplicator;
        public float XpMultiplicator
        {
            get => _xpMultiplicator;
            set
            {
                SetPropertyValue(ref _xpMultiplicator, value, nameof(XpMultiplicator));
            }
        }

        [DataMember(Name = "XpSound", Order = 37)]
        private string _xpSound;
        public string XpSound
        {
            get => _xpSound;
            set
            {
                SetPropertyValue(ref _xpSound, value, nameof(XpSound));
            }
        }

        [DataMember(Name = "DecalDuration", Order = 38)]
        private float _decalDuration;
        public float DecalDuration
        {
            get => _decalDuration;
            set
            {
                SetPropertyValue(ref _decalDuration, value, nameof(DecalDuration));
            }
        }

        [DataMember(Name = "DecalDurationLowRamDevice", Order = 39)]
        private float _decalDurationLowRamDevice;
        public float DecalDurationLowRamDevice
        {
            get => _decalDurationLowRamDevice;
            set
            {
                SetPropertyValue(ref _decalDurationLowRamDevice, value, nameof(DecalDurationLowRamDevice));
            }
        }

        [DataMember(Name = "EnemySoundLimiterType", Order = 40)]
        private int _enemySoundLimiterType = 1;
        public int EnemySoundLimiterType
        {
            get => _enemySoundLimiterType;
            set
            {
                SetPropertyValue(ref _enemySoundLimiterType, value, nameof(EnemySoundLimiterType));
            }
        }

        [DataMember(Name = "EnemySoundLimiterValue", Order = 41)]
        private float _enemySoundLimiterValue = 200.0f;
        public float EnemySoundLimiterValue
        {
            get => _enemySoundLimiterValue;
            set
            {
                SetPropertyValue(ref _enemySoundLimiterValue, value, nameof(EnemySoundLimiterValue));
            }
        }

        [DataMember(Name = "GamepadAimingDeadZone", Order = 43)]
        private float _gamepadAimingDeadZone = 0;
        public float GamepadAimingDeadZone
        {
            get => _gamepadAimingDeadZone;
            set
            {
                SetPropertyValue(ref _gamepadAimingDeadZone, value, nameof(GamepadAimingDeadZone));
            }
        }

        [DataMember(Name = "MixerWeaponAdditional", Order = 44)]
        private float _mixerWeaponAdditional = 0.3f;
        public float MixerWeaponAdditional
        {
            get => _mixerWeaponAdditional;
            set
            {
                SetPropertyValue(ref _mixerWeaponAdditional, value, nameof(MixerWeaponAdditional));
            }
        }

        [DataMember(Name = "VirtualWidth", Order = 45)]
        private int _virtualWidth = 583;
        public int VirtualWidth
        {
            get => _virtualWidth;
            set
            {
                SetPropertyValue(ref _virtualWidth, value, nameof(VirtualWidth));
            }
        }

        [DataMember(Name = "VirtualHeight", Order = 46)]
        private int _virtualHeight = 1049;
        public int VirtualHeight
        {
            get => _virtualHeight;
            set
            {
                SetPropertyValue(ref _virtualHeight, value, nameof(VirtualHeight));
            }
        }

        [DataMember(Name = "VirtualWidthDesktop", Order = 47)]
        private int _virtualWidthDesktop = 1049;
        public int VirtualWidthDesktop
        {
            get => _virtualWidthDesktop;
            set
            {
                SetPropertyValue(ref _virtualWidthDesktop, value, nameof(VirtualWidthDesktop));
            }
        }

        [DataMember(Name = "VirtualHeightDesktop", Order = 48)]
        private int _virtualHeightDesktop = 583;
        public int VirtualHeightDesktop
        {
            get => _virtualHeightDesktop;
            set
            {
                SetPropertyValue(ref _virtualHeightDesktop, value, nameof(VirtualHeightDesktop));
            }
        }

        [DataMember(Name = "PlayerSoundLimiterType", Order = 49)]
        private int _playerSoundLimiterType = 1;
        public int PlayerSoundLimiterType
        {
            get => _playerSoundLimiterType;
            set
            {
                SetPropertyValue(ref _playerSoundLimiterType, value, nameof(PlayerSoundLimiterType));
            }
        }

        [DataMember(Name = "PlayerSoundLimiterValue", Order = 50)]
        private float _playerSoundLimiterValue = 200.0f;
        public float PlayerSoundLimiterValue
        {
            get => _playerSoundLimiterValue;
            set
            {
                SetPropertyValue(ref _playerSoundLimiterValue, value, nameof(PlayerSoundLimiterValue));
            }
        }

        [DataMember(Name = "DropHitboxX", Order = 51)]
        private float _dropHitboxX = 1.0f;
        public float DropHitboxX
        {
            get => _dropHitboxX;
            set
            {
                SetPropertyValue(ref _dropHitboxX, value, nameof(DropHitboxX));
            }
        }

        [DataMember(Name = "DropHitboxY", Order = 52)]
        private float _dropHitboxY = 1.0f;
        public float DropHitboxY
        {
            get => _dropHitboxY;
            set
            {
                SetPropertyValue(ref _dropHitboxY, value, nameof(DropHitboxY));
            }
        }

        [DataMember(Name = "EnemyDeathSound", Order = 53)]
        private string _enemyDeathSound;
        public string EnemyDeathSound
        {
            get => _enemyDeathSound;
            set
            {
                SetPropertyValue(ref _enemyDeathSound, value, nameof(EnemyDeathSound));
            }
        }

        [DataMember(Name = "BloodSplash", Order = 54)]
        private string _bloodSplash;
        public string BloodSplash
        {
            get => _bloodSplash;
            set
            {
                SetPropertyValue(ref _bloodSplash, value, nameof(BloodSplash));
            }
        }

        [DataMember(Name = "MixerMusicMenu", Order = 55)]
        private float _mixerMusicMenu = 1.0f;
        public float MixerMusicMenu
        {
            get => _mixerMusicMenu;
            set
            {
                SetPropertyValue(ref _mixerMusicMenu, value, nameof(MixerMusicMenu));
            }
        }

        [DataMember(Name = "MixerMusicScene", Order = 56)]
        private float _mixerMusicScene = 1.0f;
        public float MixerMusicScene
        {
            get => _mixerMusicScene;
            set
            {
                SetPropertyValue(ref _mixerMusicScene, value, nameof(MixerMusicScene));
            }
        }

        [DataMember(Name = "MixerUI", Order = 57)]
        private float _mixerUI = 1.0f;
        public float MixerUI
        {
            get => _mixerUI;
            set
            {
                SetPropertyValue(ref _mixerUI, value, nameof(MixerUI));
            }
        }

        [DataMember(Name = "MixerWeaponMain", Order = 58)]
        private float _mixerWeaponMain = 1.0f;
        public float MixerWeaponMain
        {
            get => _mixerWeaponMain;
            set
            {
                SetPropertyValue(ref _mixerWeaponMain, value, nameof(MixerWeaponMain));
            }
        }

        [DataMember(Name = "PlayerEliminatedSound", Order = 61)]
        private string _playerEliminatedSound;
        public string PlayerEliminatedSound
        {
            get => _playerEliminatedSound;
            set
            {
                SetPropertyValue(ref _playerEliminatedSound, value, nameof(PlayerEliminatedSound));
            }
        }

        [DataMember(Name = "PlayerEliminatedSprite", Order = 62)]
        private string _playerEliminatedSprite;
        public string PlayerEliminatedSprite
        {
            get => _playerEliminatedSprite;
            set
            {
                SetPropertyValue(ref _playerEliminatedSprite, value, nameof(PlayerEliminatedSprite));
            }
        }

        [DataMember(Name = "EndOfLevelTimer", Order = 63)]
        private int _endOfLevelTimer = 7000;
        public int EndOfLevelTimer
        {
            get => _endOfLevelTimer;
            set
            {
                SetPropertyValue(ref _endOfLevelTimer, value, nameof(EndOfLevelTimer));
            }
        }

        [DataMember(Name = "MaximumXP", Order = 64)]
        private int _maximumXP = 0;
        public int MaximumXP
        {
            get => _maximumXP;
            set
            {
                SetPropertyValue(ref _maximumXP, value, nameof(MaximumXP));
            }
        }

        [DataMember(Name = "ForceXPMergeLimit", Order = 65)]
        private int _forceXPMergeLimit = 0;
        public int ForceXPMergeLimit
        {
            get => _forceXPMergeLimit;
            set
            {
                SetPropertyValue(ref _forceXPMergeLimit, value, nameof(ForceXPMergeLimit));
            }
        }

        [DataMember(Name = "CustomCursor", Order = 66)]
        private string _customCursor;
        public string CustomCursor
        {
            get => _customCursor;
            set
            {
                SetPropertyValue(ref _customCursor, value, nameof(CustomCursor));
            }
        }

        [DataMember(Name = "MeleeWeapon", Order = 67)]
        private string _meleeWeapon;
        public string MeleeWeapon
        {
            get => _meleeWeapon;
            set
            {
                SetPropertyValue(ref _meleeWeapon, value, nameof(MeleeWeapon));
            }
        }

        // Cloning
        public Garbage Clone()
        {
            return (Garbage)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
