using BathrobeCore.Audio;
using BathrobeCore.Helpers;
using BathrobeCore.UI;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanSurvivors.Shared.Screens.InGame
{
    public struct GameOverVictoryData
    {
        public string LevelID { get; set; }
        public string LevelName { get; set; }
        public string Difficulty { get; set; }
        public string DifficultyIcon { get; set; }
        public string Rank { get; set; }
        public string RankIcon { get; set; }
        public int Level { get; set; }
        public List<string> Weapons { get; set; }
        public List<string> Perks { get; set; }

        public string Duration { get; set; }
        public int Elimination { get; set; }
        public ulong Score { get; set; }
        public int XP { get; set; }
        public List<GameOverVictoryRankUp> Ranks { get; set; } = new List<GameOverVictoryRankUp>();

        public GameOverVictoryData()
        { }
    };

    public struct GameOverVictoryRankUp
    {
        public string Sprite { get; set; }
        public string NextSprite { get; set; }

        public int Progression { get; set; }

        public List<GameOverVictoryRankUpReward> Rewards { get; set; } = new List<GameOverVictoryRankUpReward>();

        public GameOverVictoryRankUp()
        { }
    }

    public struct GameOverVictoryRankUpReward
    {
        public string Name { get; set; }
        public string Sprite { get; set; }

        public GameOverVictoryRankUpReward(string name, string sprite)
        {
            Name = name;
            Sprite = sprite;
        }
    }

    public class GameOverVictory
    {
        // Data
        private Dispatcher _mainThreadDispatcher;
        private GameOverVictoryData _data;
        private bool _isOpen = false;

        // Sound
        private SoundEffect _victorySoundEffect;
        private SoundEffect _gameOverSoundEffect;
        private SoundEffect _rankUpSoundEffect;

        // Global
        private GameMain Game { get; }
        private InGameScreen InGame { get; }


        public GameOverVictory(GameMain game, InGameScreen inGame, ContentManager content)
        {
            Game = game;
            InGame = inGame;

            _mainThreadDispatcher = new Dispatcher();

            _data = new GameOverVictoryData();
            _victorySoundEffect = ResourceManager.GetInstance().LoadSoundEffect(content, ResourceManager.VICTORY_SOUND);
            _gameOverSoundEffect = ResourceManager.GetInstance().LoadSoundEffect(content, ResourceManager.GAME_OVER_SOUND);
            _rankUpSoundEffect = ResourceManager.GetInstance().LoadSoundEffect(content, ResourceManager.RANK_UP_SOUND);

            Game.GetWebView().GenerateStatisticsCard = (string username) =>
            {
                _mainThreadDispatcher.Invoke(() =>
                {
                    AnalyticsManager.GetInstance().TrackEvent("GenerateStatisticsCard");

                    var savedData = Game.GetSavedData();
                    var card = new StatisticsCardGenerator(InGame.GetGame().GetGraphicsDeviceManager().GraphicsDevice, Game.Content);

                    Game.GetGameData().DifficultiesDictionary.TryGetValue(savedData.Difficulty, out var difficulty);

                    // Save
                    Game.GetSavedData().PlayerName = username;
                    Save.SaveToBinary(Game.GetSavedData());

                    card.GenerateAndSave(new StatisticsCardGenerator.StatisticsCardData
                    {
                        LevelName = _data.LevelName,
                        UserName = username,
                        Difficulty = _data.Difficulty,
                        DifficultyIcon = NormalizeSpritePath(_data.DifficultyIcon, false),
                        Rank = _data.Rank,
                        RankIcon = NormalizeSpritePath(_data.RankIcon, false),
                        Score = _data.Score,
                        Kill = _data.Elimination,
                        Level = _data.Level,
                        Duration = InGame.GetGameDuration(),
                        WeaponsIcon = _data.Weapons.Select(x => NormalizeSpritePath(x, false)).ToList(),
                        PerksIcon = _data.Perks.Select(x => NormalizeSpritePath(x, false)).ToList()
                    });
                });
            };
        }

        public void OpenGameOver()
        {
            _isOpen = true;
            AudioMixer.GetInstance().Play(_gameOverSoundEffect, ResourceManager.MIXER[(int)Mixer.UI]);
            var savedData = Game.GetSavedData();

            InitData();
            if (!savedData.CustomGameEnabled) // Disable XP if custom game is enabled
                CalculateRank();

            Game.GetWebView().SendGameOver(_data);
        }

        public void Update()
        {
            _mainThreadDispatcher.WorkLoop();
        }

        public void OpenVictory()
        {
            _isOpen = true;
            AudioMixer.GetInstance().Play(_victorySoundEffect, ResourceManager.MIXER[(int)Mixer.UI]);
            var savedData = Game.GetSavedData();

            InitData();

            if (!savedData.CustomGameEnabled) // Disable XP if custom game is enabled
                CalculateRank();
            Game.GetWebView().SendVictory(_data);

            // Specific victory code
            var nonDraftScenes = Game.GetGameData().Scenes.Where(x => x.Draft == false).Select(x => x.StringId).ToList();
            var currLevelPosition = Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList().FindIndex(x => x.StringId == InGame.GetLevelId());

            if (currLevelPosition >= Game.GetSavedData().CurrentLevel && InGame.GetLevel().GetScene().Draft == false)
                savedData.CurrentLevel = currLevelPosition + 1;

            string levelId = InGame.GetLevelId();

            // Update completed level only if custom game is disable
            if (!savedData.CustomGameEnabled)
            {
                // Ensure the key exists in LevelsDifficulties, if not, initialize it
                if (!savedData.LevelsDifficulties.ContainsKey(levelId))
                    savedData.LevelsDifficulties[levelId] = new List<string>();

                // Add the difficulty only if it doesn't already exist
                if (!savedData.LevelsDifficulties[levelId].Contains(savedData.Difficulty))
                    savedData.LevelsDifficulties[levelId].Add(savedData.Difficulty);

                string playerId = InGame.GetPlayerData().StringId;

                // Initialize dictionaries if they don't exist
                if (!savedData.PlayerLevelsDifficulties.ContainsKey(playerId))
                    savedData.PlayerLevelsDifficulties[playerId] = new Dictionary<string, List<string>>();

                if (!savedData.PlayerLevelsDifficulties[playerId].ContainsKey(levelId))
                    savedData.PlayerLevelsDifficulties[playerId][levelId] = new List<string>();

                // Add the difficulty for this specific player
                if (!savedData.PlayerLevelsDifficulties[playerId][levelId].Contains(savedData.Difficulty))
                    savedData.PlayerLevelsDifficulties[playerId][levelId].Add(savedData.Difficulty);
            }

            Save.SaveToBinary(savedData);

            // Achievements
            int lastNonDraftIndex = nonDraftScenes.Count - 1;
            if (currLevelPosition == lastNonDraftIndex)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.HAVE_FUN); // Unlock after last level finished

            if (InGame.GetLevelId() == "ed19d05c-d74a-49d4-b735-7e1cfa5a6d1e" && InGame.GetPlayerData().StringId == "0eb426be-59f4-49ab-afdd-173e23f099c0")
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.OH_THATS_HOW_YOU_SURVIVED);

            if (Game.GetSavedData().Difficulty == "903b0718-0eb1-4445-b84b-d1188a004c4b" && InGame.PlayerWeaponCount() == 1)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.SURVIVOR);

            // List of difficulty IDs
            string[] difficultyIds = new string[]
            {
                "054056a6-b9b1-40be-af03-cd684ebec250", // Easy
                "8840c3bf-5989-49c8-8157-aeed8274da81", // Normal
                "903b0718-0eb1-4445-b84b-d1188a004c4b", // Heroic
                "bd8b7339-a2c9-48a1-a0ba-0294b3858d46", // Legendary
                "3f42ca7e-6c5e-44a8-b2a7-f1dd4817c034"  // Mythic
            };

            var completedDifficulties = new List<string>();
            foreach (var diffId in difficultyIds)
            {
                bool allCompleted = nonDraftScenes.All(sceneId =>
                    savedData.LevelsDifficulties.ContainsKey(sceneId) &&
                    savedData.LevelsDifficulties[sceneId].Contains(diffId)
                );

                if (allCompleted)
                {
                    switch (diffId)
                    {
                        case "054056a6-b9b1-40be-af03-cd684ebec250": // Easy
                            Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.ROOKIE);
                            break;
                        case "8840c3bf-5989-49c8-8157-aeed8274da81": // Normal
                            Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.SOLDIER);
                            break;
                        case "903b0718-0eb1-4445-b84b-d1188a004c4b": // Heroic
                            Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.SPARTAN);
                            break;
                        case "bd8b7339-a2c9-48a1-a0ba-0294b3858d46": // Legendary
                            Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.LEGEND);
                            Game.GetSavedData().MythicIsUnlocked = true;
                            Save.SaveToBinary(Game.GetSavedData());
                            break;
                        case "3f42ca7e-6c5e-44a8-b2a7-f1dd4817c034": // Mythic
                            Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.MYTH);
                            break;
                    }
                    completedDifficulties.Add(diffId);
                }
            }

            var timeScale = InGame.GetFinalTimeScale();
            if (timeScale == 1.5)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.NOT_BAD);
            else if (timeScale == 2.0)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.IMPRESSIVE);
            else if (timeScale == 3.0)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.HAIL_TO_THE_KING);

            if (InGame.GetLevelId() == "8d447325-7af5-4924-9ae4-3316c20ce685" && Game.GetSavedData().Difficulty == "bd8b7339-a2c9-48a1-a0ba-0294b3858d46" && timeScale == 3.0)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.DEMON);

            if (completedDifficulties.Count == difficultyIds.Length)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.THE_GREAT_JOURNEY);

            // Finish a level using only human weapons
            var loadoutData = InGame.GetLoadout().GetLoadoutData();

            if (loadoutData.Weapons.All(w => w.IsHuman))
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.OOHRAH);
            if (loadoutData.Weapons.All(w => w.IsCovenant))
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.WORT);

            // Finish the entire campaign with a specific character
            string targetCharacterId = "eced0bdf-c9f0-4fcf-bc56-aba10d343664";
            string currentPlayerId = InGame.GetPlayerData().StringId;

            if (currentPlayerId == targetCharacterId)
            {
                // Check if this specific player has completed all non-draft scenes
                bool hasCompletedAllCampaignLevels = nonDraftScenes.All(sceneId =>
                    savedData.PlayerLevelsDifficulties.ContainsKey(currentPlayerId) &&
                    savedData.PlayerLevelsDifficulties[currentPlayerId].ContainsKey(sceneId)
                );

                if (hasCompletedAllCampaignLevels)
                    Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.INFECTION);
            }

            // 100% completion (All missions, all difficulties, all characters)
            if (Game.GetGameData().PlayersDictionary != null)
            {
                var allPlayableCharacterIds = Game.GetGameData().PlayersDictionary.Keys.ToList();
                bool isAbsoluteCompletionist = true;

                foreach (var charId in allPlayableCharacterIds)
                {
                    foreach (var sceneId in nonDraftScenes)
                    {
                        foreach (var diffId in difficultyIds)
                        {
                            // Check if the dictionary contains the character, the level, and the difficulty
                            if (!savedData.PlayerLevelsDifficulties.ContainsKey(charId) ||
                                !savedData.PlayerLevelsDifficulties[charId].ContainsKey(sceneId) ||
                                !savedData.PlayerLevelsDifficulties[charId][sceneId].Contains(diffId))
                            {
                                isAbsoluteCompletionist = false;
                                break;
                            }
                        }
                        if (!isAbsoluteCompletionist) break; // Break early to save performance
                    }
                    if (!isAbsoluteCompletionist) break;
                }

                if (isAbsoluteCompletionist)
                    Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.ENDGAME);
            }
        }

        private void InitData()
        {
            FillCommonData();

            double milliseconds = InGame.GetGameDuration();
            int totalMinutes = (int)(milliseconds / 60000);
            int remainingSeconds = (int)(milliseconds % 60000) / 1000;
            _data.Duration = $"{totalMinutes:D2}:{remainingSeconds:D2}";

            _data.Elimination = InGame.GetKills();
            _data.Score = InGame.GetScore();

            Game.GetGamePlatformAPI()?.IncreaseKill(_data.Elimination);
            Game.GetGamePlatformAPI()?.IncreaseMeleeKill(InGame.GetMeleeKills());
        }

        private void FillCommonData()
        {
            var savedData = Game.GetSavedData();

            // Level info
            _data.LevelID = InGame.GetLevelId();
            _data.LevelName = InGame.GetLevel().GetScene().Name;

            // Difficulty info
            if (Game.GetGameData().DifficultiesDictionary.TryGetValue(savedData.Difficulty, out var difficulty))
            {
                _data.Difficulty = difficulty.Name;
                _data.DifficultyIcon = NormalizeSpritePath(difficulty.Sprite, true);
            }

            // Rank info
            _data.Rank = Game.GetGameData().Rank.Levels[savedData.Rank].Name;
            _data.RankIcon = NormalizeSpritePath(Game.GetGameData().Rank.Levels[savedData.Rank].Sprite, true);

            // Player level
            _data.Level = InGame.GetPlayerEntity().Get<LevelComponent>().Level;

            // Loadout icons
            var loadout = InGame.GetLoadout().GetLoadoutData();
            _data.Weapons = loadout.Weapons.Where(x => x.Img != null).Select(x => NormalizeSpritePath(x.Img, true)).ToList();
            _data.Perks = loadout.Perks.Where(x => x.Img != null).Select(x => NormalizeSpritePath(x.Img, true)).ToList();
        }

        private string NormalizeSpritePath(string path, bool forWebView)
        {
            if (string.IsNullOrEmpty(path))
                return path;

            if (forWebView)
                return path.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
            else
                return path.Replace("./", "ui/");
        }


        private void CalculateRank()
        {
            // Update Rank
            if (InGame.GetGameData().Rank.CalculationType == (int)Structs.CalculationTypeEnum.ByKills)
                _data.XP = _data.Elimination / Game.GetGameData().Rank.DivideValue;
            else
                _data.XP = (int)_data.Score / Game.GetGameData().Rank.DivideValue;
            Game.GetSavedData().RankXP += _data.XP;

            var levelsCopy = new List<RankLevel>(Game.GetGameData().Rank.Levels);
            levelsCopy.Add(new RankLevel("max")); // Add max level

            if (Game.GetSavedData().Rank + 1 < levelsCopy.Count - 1)
            {
                bool isRankUp = false;

                // Check if rank up?
                while (Game.GetSavedData().RankXP >= levelsCopy[Game.GetSavedData().Rank + 1].Threshold)
                {
                    var tempRankUp = new GameOverVictoryRankUp();
                    isRankUp = true;

                    tempRankUp.Progression = 100;
                    tempRankUp.Sprite = levelsCopy[Game.GetSavedData().Rank].Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
                    tempRankUp.NextSprite = levelsCopy[Game.GetSavedData().Rank + 1].Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

                    // Up rank and reset XP
                    Game.GetSavedData().RankXP -= levelsCopy[Game.GetSavedData().Rank + 1].Threshold;
                    Game.GetSavedData().Rank++;

                    // Rewards
                    var rankLevelData = levelsCopy[Game.GetSavedData().Rank];
                    Game.GetSavedData().SpartanPoint += rankLevelData.SP;
                    Game.GetSavedData().SpartanPointTotal += rankLevelData.SP;
                    if (rankLevelData.SP > 0)
                        tempRankUp.Rewards.Add(new GameOverVictoryRankUpReward(rankLevelData.SP + " Upgrade Points", "./img/SP.svg"));

                    if (rankLevelData.WeaponId != null && rankLevelData.WeaponId.Length > 0)
                    {
                        Game.GetSavedData().UnlockedWeaponsId.Add(rankLevelData.WeaponId);
                        Game.GetGameData().WeaponsDictionary.TryGetValue(rankLevelData.WeaponId, out var weaponData);
                        if (weaponData != null)
                            tempRankUp.Rewards.Add(new GameOverVictoryRankUpReward(weaponData.Name, weaponData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./")));
                    }

                    if (rankLevelData.PerkId != null && rankLevelData.PerkId.Length > 0)
                    {
                        Game.GetSavedData().UnlockedPerksId.Add(rankLevelData.PerkId);

                        if (Game.GetGameData().PerksDictionary.TryGetValue(rankLevelData.PerkId, out var perkData))
                            tempRankUp.Rewards.Add(new GameOverVictoryRankUpReward(perkData.Name, perkData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./")));
                    }

                    _data.Ranks.Add(tempRankUp);

                    if (Game.GetSavedData().Rank + 1 > levelsCopy.Count - 1)
                        break;
                }

                if (isRankUp)
                    AudioMixer.GetInstance().Play(_rankUpSoundEffect, ResourceManager.MIXER[(int)Mixer.UI]);
            }
            Save.SaveToBinary(Game.GetSavedData());

            // Calculate current level progression
            var rankUp = new GameOverVictoryRankUp();
            rankUp.Sprite = levelsCopy[Game.GetSavedData().Rank].Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

            if (!(Game.GetSavedData().Rank + 1 >= levelsCopy.Count))
                rankUp.NextSprite = levelsCopy[Game.GetSavedData().Rank + 1].Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

            if (Game.GetGameData().Rank.Levels.Count - 1 == Game.GetSavedData().Rank)
            {
                rankUp.Progression = 100; // 100%, max level
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.FORERUNNER);
            }
            else
                rankUp.Progression = (int)((double)Game.GetSavedData().RankXP / (double)levelsCopy[Game.GetSavedData().Rank + 1].Threshold * 100);
            _data.Ranks.Add(rankUp);
        }

        public GameOverVictoryData GetData()
        {
            return _data;
        }

        public bool IsOpen()
        {
            return _isOpen;
        }
    }
}
