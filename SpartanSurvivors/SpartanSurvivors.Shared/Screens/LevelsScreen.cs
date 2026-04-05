using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Screens
{
    public struct LevelsScreenData
    {
        public int LatestUnlockedLevel { get; set; }

        public bool CongratulationsModal { get; set; }

        public List<LevelsScreenLevelData> Levels { get; set; }
    };

    public class LevelsScreenLevelData : Scene
    {
        [DataMember(Order = 8)]
        public List<string> Difficulties { get; set; } = new List<string>();
    };

    public struct LevelsDifficultiesData
    {
        public string CurrentDifficulty { get; set; }
        public List<Difficulty> Difficulties { get; set; }
    }

    public struct LevelsPlayerData
    {
        public string CurrentPlayer { get; set; }
        public List<Player> Players { get; set; }
    }

    public class LevelsScreen : GameScreenExtended
    {
        private SpriteBatch _spriteBatch;
        private new GameMain Game => (GameMain)base.Game;

        public LevelsScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/levels");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "Levels");
        }

        private List<LevelsScreenLevelData> ConvertScenesToLevels(List<Scene> scenes)
        {
            List<LevelsScreenLevelData> levelsData = new List<LevelsScreenLevelData>();

            foreach (Scene scene in scenes)
            {
                var savedData = Game.GetSavedData();
                savedData.LevelsDifficulties.TryGetValue(scene.StringId, out var difficulties);

                LevelsScreenLevelData levelData = new LevelsScreenLevelData
                {
                    StringId = scene.StringId,
                    Name = scene.Name,
                    Description = scene.Description,
                    Image = scene.Image.Replace(WebView.WEBVIEW_FOLDER_PATH, "./"),
                    Map = scene.Map,
                    Music = scene.Music,
                    Waves = scene.Waves,
                    Draft = scene.Draft,
                    Difficulties = difficulties ?? new List<string>() // Ensure an empty list if not found
                };

                levelsData.Add(levelData);
            }

            return levelsData;
        }


        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            base.LoadContent();

            Game.GetWebView().GetLevels = () =>
            {
                var tempLevelsScreenData = new LevelsScreenData();
                tempLevelsScreenData.LatestUnlockedLevel = Game.GetSavedData().CurrentLevel;

                // Show the modal?
                if (Game.GetSavedData().CurrentLevel >= Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList().Count
                    && !Game.GetSavedData().CongratulationsModal)
                {
                    tempLevelsScreenData.CongratulationsModal = true;

                    var save = Game.GetSavedData();
                    save.CongratulationsModal = true;
                    Save.SaveToBinary(save);
                }
                else
                    tempLevelsScreenData.CongratulationsModal = false;

                var levels = Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList();
                tempLevelsScreenData.Levels = ConvertScenesToLevels(levels);

                var json = JsonConvert.SerializeObject(tempLevelsScreenData);
                return json;
            };

            Game.GetWebView().GetDifficulties = () =>
            {
                var temp = new LevelsDifficultiesData();
                temp.CurrentDifficulty = Game.GetSavedData().Difficulty;
                temp.Difficulties = Game.GetGameData().Difficulties;

                // Remove "Mythic" difficulty unless condition is true
                if (Game.GetSavedData().MythicIsUnlocked != true)
                {
                    temp.Difficulties = temp.Difficulties
                        .Where(x => x.StringId != "3f42ca7e-6c5e-44a8-b2a7-f1dd4817c034")
                        .ToList();
                }

                temp.Difficulties.ForEach(x => x.Sprite = x.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./"));

                var json = JsonConvert.SerializeObject(temp);
                return json;
            };

            Game.GetWebView().GetPlayers = () =>
            {
                var temp = new LevelsPlayerData();
                var savedData = Game.GetSavedData();
                var gameData = Game.GetGameData();

                temp.CurrentPlayer = savedData.Player;
                temp.Players = gameData.Players.Where(x => x.Draft == false).Select(x => x.Clone()).ToList();

                var requiredLevelIds = gameData.Scenes.Where(x => x.Draft == false).Select(x => x.StringId).ToList();
                var orderedDifficultyIds = gameData.Difficulties.Select(d => d.StringId).ToList();

                foreach (var player in temp.Players)
                {
                    player.Icon = player.Icon?.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
                    player.SmallIcon = player.SmallIcon?.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

                    // Initialize the new list
                    player.CompletedDifficulties = new List<string>();

                    // Check if we have any recorded completions for this specific player
                    if (savedData.PlayerLevelsDifficulties != null &&
                        savedData.PlayerLevelsDifficulties.TryGetValue(player.StringId, out var levelsDict))
                    {
                        foreach (var diffId in orderedDifficultyIds)
                        {
                            // Check if THIS difficulty was completed on EVERY required level
                            bool hasCompletedEntireCampaignOnThisDifficulty = requiredLevelIds.Count > 0 && requiredLevelIds.All(levelId =>
                                levelsDict.ContainsKey(levelId) &&
                                levelsDict[levelId].Contains(diffId)
                            );

                            // If they beat the whole campaign on this difficulty, add the icon
                            if (hasCompletedEntireCampaignOnThisDifficulty)
                            {
                                if (gameData.DifficultiesDictionary.TryGetValue(diffId, out var diffData))
                                {
                                    string iconPath = diffData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
                                    player.CompletedDifficulties.Add(iconPath);
                                }
                            }
                        }
                    }
                }

                var json = JsonConvert.SerializeObject(temp);
                return json;
            };
        }

        public override void Update(GameTime gameTime)
        {
            var keyboardStateExtended = KeyboardExtended.GetState();
            var gamePadStateExtended = GamePadExtended.GetState();

            if (keyboardStateExtended.WasKeyPressed(Keys.Escape)
                || gamePadStateExtended.WasKeyPressed(Buttons.B))
                GoBack();
        }

        public override void Draw(GameTime gameTime)
        {
            Game.PreDraw();
            Game.PostDraw(_spriteBatch);
        }

        public void GoBack()
        {
            Game.LoadMainMenu();
        }
    }
}
