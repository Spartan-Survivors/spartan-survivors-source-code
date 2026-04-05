using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    public enum Mixer
    {
        MusicMenu = 0,
        MusicScene,
        UI,
        WeaponMain,
        WeaponAdditional,

        Count
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Garbage
    {
        [DataMember(Name = "DefaultPlayerId", Order = 5)]
        public string DefaultPlayerId { get; set; }

        [DataMember(Name = "EnemyHurtSound", Order = 15)]
        public string EnemyHurtSound { get; set; }

        [DataMember(Name = "MenuMusic", Order = 20)]
        public string MenuMusic { get; set; }

        [DataMember(Name = "ButtonSound", Order = 2)]
        public string ButtonSound { get; set; }

        [DataMember(Name = "ImpactEffect", Order = 18)]
        public string ImpactEffect { get; set; }

        [DataMember(Name = "XpAnimTexture", Order = 34)]
        public string XpAnimTexture { get; set; }

        [DataMember(Name = "BigXpAnimTexture", Order = 0)]
        public string BigXpAnimTexture { get; set; }

        [DataMember(Name = "LevelUpSound", Order = 19)]
        public string LevelUpSound { get; set; }

        [DataMember(Name = "RankUpSound", Order = 21)]
        public string RankUpSound { get; set; }

        [DataMember(Name = "VictorySound", Order = 31)]
        public string VictorySound { get; set; }

        [DataMember(Name = "GameOverSound", Order = 16)]
        public string GameOverSound { get; set; }

        [DataMember(Name = "XpSound", Order = 37)]
        public string XpSound { get; set; }

        [DataMember(Name = "XpInitialStep", Order = 35)]
        public float XpInitialStep { get; set; } = 5.0f;

        [DataMember(Name = "XpMultiplicator", Order = 36)]
        public float XpMultiplicator { get; set; } = 2.0f;

        [DataMember(Name = "DefaultExplosionTexture", Order = 4)]
        public string DefaultExplosionTexture { get; set; }

        [DataMember(Name = "DefaultExplosionCraterTexture", Order = 3)]
        public string DefaultExplosionCraterTexture { get; set; }

        [DataMember(Name = "BloodDecal", Order = 1)]
        public string BloodDecal { get; set; }

        [DataMember(Name = "ScoreDuration", Order = 28)]
        public float ScoreDuration { get; set; }

        [DataMember(Name = "ScoreYOffset", Order = 30)]
        public float ScoreYOffset { get; set; }

        [DataMember(Name = "ScoreScale", Order = 29)]
        public float ScoreScale { get; set; }

        [DataMember(Name = "ScoreColorR", Order = 27)]
        public float ScoreColorR { get; set; }

        [DataMember(Name = "ScoreColorG", Order = 26)]
        public float ScoreColorG { get; set; }

        [DataMember(Name = "ScoreColorB", Order = 25)]
        public float ScoreColorB { get; set; }

        [DataMember(Name = "XPMaximumOrb", Order = 32)]
        public int XPMaximumOrb { get; set; } = 50;

        [DataMember(Name = "XPTimerOrb", Order = 33)]
        public float XPTimerOrb { get; set; } = 5.0f;

        [DataMember(Name = "RespawnMaximum", Order = 23)]
        public int RespawnMaximum { get; set; } = 10;

        [DataMember(Name = "RespawnActivationThreshold", Order = 22)]
        public int RespawnActivationThreshold { get; set; } = 30;

        [DataMember(Name = "RespawnTimer", Order = 24)]
        public float RespawnTimer { get; set; } = 2000.0f;

        [DataMember(Name = "GamepadDeadZone", Order = 17)]
        public float GamepadDeadZone { get; set; } = 0.02f;

        // Drop
        [DataMember(Name = "DropSpawnSound", Order = 12)]
        public string DropSpawnSound { get; set; }

        // Drop Health
        [DataMember(Name = "DropHealthSprite", Order = 9)]
        public string DropHealthSprite { get; set; }
        [DataMember(Name = "DropHealthSound", Order = 8)]
        public string DropHealthSound { get; set; }

        // Drop Level Up
        [DataMember(Name = "DropLevelUpSprite", Order = 11)]
        public string DropLevelUpSprite { get; set; }
        [DataMember(Name = "DropLevelUpSound", Order = 10)]
        public string DropLevelUpSound { get; set; }

        // Drop Fallout
        [DataMember(Name = "DropFalloutSprite", Order = 7)]
        public string DropFalloutSprite { get; set; }
        [DataMember(Name = "DropFalloutSound", Order = 6)]
        public string DropFalloutSound { get; set; }

        // Drop Teleport
        [DataMember(Name = "DropTeleportSprite", Order = 14)]
        public string DropTeleportSprite { get; set; }
        [DataMember(Name = "DropTeleportSound", Order = 13)]
        public string DropTeleportSound { get; set; }

        // Drop Magnet
        [DataMember(Name = "DropMagnetSprite", Order = 59)]
        public string DropMagnetSprite { get; set; }
        [DataMember(Name = "DropMagnetSound", Order = 60)]
        public string DropMagnetSound { get; set; }

        // Drop Damage Boost
        [DataMember(Name = "DropDamageSprite", Order = 66)]
        public string DropDamageSprite { get; set; }
        [DataMember(Name = "DropDamageSound", Order = 67)]
        public string DropDamageSound { get; set; }
        [DataMember(Name = "DropDamageValue", Order = 68)]
        public int DropDamageValue { get; set; }
        [DataMember(Name = "DropDamageDuration", Order = 69)]
        public float DropDamageDuration { get; set; }
        [DataMember(Name = "DropDamageColorB", Order = 70)]
        public float DropDamageColorB { get; set; }
        [DataMember(Name = "DropDamageColorG", Order = 71)]
        public float DropDamageColorG { get; set; }
        [DataMember(Name = "DropDamageColorR", Order = 72)]
        public float DropDamageColorR { get; set; }
        [DataMember(Name = "DropDamageColorA", Order = 73)]
        public float DropDamageColorA { get; set; }

        // Drop Speed Boost
        [DataMember(Name = "DropSpeedSprite", Order = 74)]
        public string DropSpeedSprite { get; set; }
        [DataMember(Name = "DropSpeedSound", Order = 75)]
        public string DropSpeedSound { get; set; }
        [DataMember(Name = "DropSpeedValue", Order = 76)]
        public int DropSpeedValue { get; set; }
        [DataMember(Name = "DropSpeedDuration", Order = 77)]
        public float DropSpeedDuration { get; set; }
        [DataMember(Name = "DropSpeedColorB", Order = 78)]
        public float DropSpeedColorB { get; set; }
        [DataMember(Name = "DropSpeedColorG", Order = 79)]
        public float DropSpeedColorG { get; set; }
        [DataMember(Name = "DropSpeedColorR", Order = 80)]
        public float DropSpeedColorR { get; set; }
        [DataMember(Name = "DropSpeedColorA", Order = 81)]
        public float DropSpeedColorA { get; set; }

        // Drop Overshield
        [DataMember(Name = "DropOvershieldSprite", Order = 82)]
        public string DropOvershieldSprite { get; set; }
        [DataMember(Name = "DropOvershieldSound", Order = 83)]
        public string DropOvershieldSound { get; set; }
        [DataMember(Name = "DropOvershieldValue", Order = 84)]
        public int DropOvershieldValue { get; set; }
        [DataMember(Name = "DropOvershieldDecay", Order = 85)]
        public int DropOvershieldDecay { get; set; }
        [DataMember(Name = "DropOvershieldTimer", Order = 86)]
        public int DropOvershieldTimer { get; set; }
        [DataMember(Name = "DropOvershieldColorB", Order = 87)]
        public float DropOvershieldColorB { get; set; }
        [DataMember(Name = "DropOvershieldColorG", Order = 88)]
        public float DropOvershieldColorG { get; set; }
        [DataMember(Name = "DropOvershieldColorR", Order = 89)]
        public float DropOvershieldColorR { get; set; }

        // Other
        [DataMember(Order = 38)]
        public float DecalDuration { get; set; } = 10000.0f;
        [DataMember(Order = 39)]
        public float DecalDurationLowRamDevice { get; set; } = 5000.0f;

        [DataMember(Order = 40)]
        public int EnemySoundLimiterType { get; set; } = 1;
        [DataMember(Order = 41)]
        public float EnemySoundLimiterValue { get; set; } = 200;

        [DataMember(Order = 43)]
        public float GamepadAimingDeadZone { get; set; } = 0.02f;

        [DataMember(Order = 44)]
        public float MixerWeaponAdditional { get; set; } = 1.0f;

        [DataMember(Order = 45)]
        public int VirtualWidth { get; set; } = 583;

        [DataMember(Order = 46)]
        public int VirtualHeight { get; set; } = 1049;

        [DataMember(Order = 47)]
        public int VirtualWidthDesktop { get; set; } = 1049;

        [DataMember(Order = 48)]
        public int VirtualHeightDesktop { get; set; } = 583;

        [DataMember(Order = 49)]
        public int PlayerSoundLimiterType { get; set; } = 1;
        [DataMember(Order = 50)]
        public float PlayerSoundLimiterValue { get; set; } = 200;

        [DataMember(Order = 51)]
        public float DropHitboxX { get; set; }
        [DataMember(Order = 52)]
        public float DropHitboxY { get; set; }

        [DataMember(Order = 53)]
        public string EnemyDeathSound { get; set; }

        [DataMember(Order = 54)]
        public string BloodSplash { get; set; }

        [DataMember(Order = 55)]
        public float MixerMusicMenu { get; set; } = 1.0f;

        [DataMember(Order = 56)]
        public float MixerMusicScene { get; set; } = 1.0f;

        [DataMember(Order = 57)]
        public float MixerUI { get; set; } = 1.0f;

        [DataMember(Order = 58)]
        public float MixerWeaponMain { get; set; } = 1.0f;

        [DataMember(Order = 61)]
        public string PlayerEliminatedSound { get; set; }

        [DataMember(Order = 62)]
        public string PlayerEliminatedSprite { get; set; }

        [DataMember(Order = 63)]
        public int EndOfLevelTimer { get; set; } = 7000;

        [DataMember(Order = 64)]
        public int MaximumXP { get; set; } = 0;

        [DataMember(Order = 65)]
        public int ForceXPMergeLimit { get; set; } = 0;

        [DataMember(Order = 66)]
        public string CustomCursor { get; set; }

        [DataMember(Order = 67)]
        public string MeleeWeapon { get; set; }
    }
}
