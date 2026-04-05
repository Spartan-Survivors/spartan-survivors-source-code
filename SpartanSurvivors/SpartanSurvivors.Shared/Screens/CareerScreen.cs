using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Screens.InGame;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;

namespace SpartanSurvivors.Shared.Screens
{
    public struct CareerRankData
    {
        public string StringID { get; set; }

        public string Title { get; set; }

        public string Sprite { get; set; }

        public int TotalXP { get; set; }

        public int XP { get; set; }

        public int Progression { get; set; }

        public bool Active { get; set; } = false;

        public List<GameOverVictoryRankUpReward> Rewards { get; set; } = new List<GameOverVictoryRankUpReward>();

        public CareerRankData()
        { }
    };

    public class CareerScreen : GameScreenExtended
    {
        private SpriteBatch _spriteBatch;

        private new GameMain Game => (GameMain)base.Game;

        public CareerScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/career");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "Career");
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            base.LoadContent();

            Game.GetWebView().GetRanks = () =>
            {
                // Get data
                var ranks = new List<CareerRankData>();
                int id = 0;

                var playerXP = Game.GetSavedData().RankXP;
                var playerRank = Game.GetSavedData().Rank + 1;

                // Format data
                var ranksList = new List<RankLevel>(Game.GetGameData().Rank.Levels);
                ranksList.Reverse();
                id = ranksList.Count - 1;

                ranksList.ForEach(rank =>
                {
                    var tempCareerRankData = new CareerRankData();
                    tempCareerRankData.StringID = id.ToString();
                    tempCareerRankData.Title = rank.Name;
                    tempCareerRankData.Sprite = rank.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
                    tempCareerRankData.TotalXP = rank.Threshold;

                    // Progression
                    if (playerRank < id)
                    {
                        tempCareerRankData.Progression = 0;
                        tempCareerRankData.XP = 0;
                        tempCareerRankData.Active = false;
                    }
                    else if (playerRank > id)
                    {
                        tempCareerRankData.Progression = 100;
                        tempCareerRankData.XP = tempCareerRankData.TotalXP;
                        tempCareerRankData.Active = false;
                    }
                    else
                    {
                        tempCareerRankData.Progression = (int)((double)playerXP / (double)rank.Threshold * 100);
                        tempCareerRankData.XP = playerXP;
                        tempCareerRankData.Active = true;
                    }

                    // Rewards
                    if (rank.SP > 0)
                        tempCareerRankData.Rewards.Add(new GameOverVictoryRankUpReward(rank.SP + " Upgrade Points", "./img/SP.svg"));

                    if (rank.WeaponId != null && rank.WeaponId.Length > 0)
                    {
                        if (Game.GetGameData().WeaponsDictionary.TryGetValue(rank.WeaponId, out var weaponData))
                            tempCareerRankData.Rewards.Add(new GameOverVictoryRankUpReward(weaponData.Name, weaponData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./")));
                    }

                    if (rank.PerkId != null && rank.PerkId.Length > 0)
                    {

                        if (Game.GetGameData().PerksDictionary.TryGetValue(rank.PerkId, out var perkData))
                            tempCareerRankData.Rewards.Add(new GameOverVictoryRankUpReward(perkData.Name, perkData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./")));
                    }


                    ranks.Add(tempCareerRankData);
                    id--;
                });

                // Serialize
                var json = JsonConvert.SerializeObject(ranks);
                return json;
            };
        }

        public override void UnloadContent()
        {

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
