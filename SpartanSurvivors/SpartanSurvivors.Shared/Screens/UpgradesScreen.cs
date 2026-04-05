using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;

namespace SpartanSurvivors.Shared.Screens
{

    public struct UpgradesScreenUpgrade
    {
        public string StringID { get; set; }

        public string Sprite { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int Level { get; set; }

        public int MaxLevel { get; set; }

        public int SP { get; set; }
    };

    public struct UpgradesScreenData
    {
        public int SP { get; set; }

        public List<UpgradesScreenUpgrade> Upgrades { get; set; } = new List<UpgradesScreenUpgrade>();

        public UpgradesScreenData()
        { }
    };

    public class UpgradesScreen : GameScreenExtended
    {
        private readonly ContentManager _contentManager;
        private SpriteBatch _spriteBatch;

        private new GameMain Game => (GameMain)base.Game;

        public UpgradesScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/upgrades");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "Upgrades");

            _contentManager = new ContentManager(game.Services) { RootDirectory = game.Content.RootDirectory };
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            base.LoadContent();

            Game.GetWebView().ResetUpgrades = () =>
            {
                // Reset
                Game.GetSavedData().SpartanPoint = Game.GetSavedData().SpartanPointTotal;
                var oldUnlockedGlobalPerksId = Game.GetSavedData().UnlockedUpgradePerksId.ToArray().Clone();
                Game.GetSavedData().UnlockedUpgradePerksId = new List<string>();
                Save.SaveToBinary(Game.GetSavedData());

                AnalyticsManager.GetInstance().TrackEvent("upgrade_reset", new Dictionary<string, object>() {
                    { "rank", Game.GetSavedData().Rank },
                    { "recovered_sp", Game.GetSavedData().SpartanPoint },
                    { "unlocked_upgrades", oldUnlockedGlobalPerksId }
                });

                return (int)Game.GetSavedData().SpartanPoint;
            };

            Game.GetWebView().GetUpgrades = () =>
            {
                var upgrades = new UpgradesScreenData();
                upgrades.SP = (int)Game.GetSavedData().SpartanPoint;

                Game.GetGameData().ShopPerks.ForEach(perk =>
                {
                    // Retrieve the perk data
                    var perkData = Game.GetGameData().Perks.Find(x => x.StringId == perk);

                    var tempCareerRankData = new UpgradesScreenUpgrade();
                    tempCareerRankData.StringID = perkData.StringId;
                    tempCareerRankData.Sprite = perkData.Sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");

                    int level = 0;
                    int maxLevel = 0;

                    Perk displayPerk = null; // What to show (next level or current if maxed)
                    Perk evolutionPerk = perkData;

                    bool foundNextLocked = false;

                    while (evolutionPerk != null)
                    {
                        maxLevel++;

                        bool isUnlocked = Game.GetSavedData().UnlockedUpgradePerksId.Contains(evolutionPerk.StringId);

                        if (isUnlocked)
                        {
                            level++;
                        }
                        else if (!foundNextLocked)
                        {
                            // This is the next level to unlock – show this as preview
                            displayPerk = evolutionPerk;
                            foundNextLocked = true;
                        }

                        // Get next evolution
                        if (evolutionPerk.EvolutionPerkId != null &&
                            Game.GetGameData().PerksDictionary.TryGetValue(evolutionPerk.EvolutionPerkId, out var nextPerk))
                        {
                            evolutionPerk = nextPerk;
                        }
                        else
                        {
                            break;
                        }
                    }

                    // If all levels are unlocked, show the last one
                    if (displayPerk == null)
                    {
                        // We need to find the last unlocked perk to display
                        evolutionPerk = perkData;
                        Perk lastUnlocked = perkData;

                        while (evolutionPerk != null)
                        {
                            if (Game.GetSavedData().UnlockedUpgradePerksId.Contains(evolutionPerk.StringId))
                            {
                                lastUnlocked = evolutionPerk;
                            }

                            if (evolutionPerk.EvolutionPerkId != null &&
                                Game.GetGameData().PerksDictionary.TryGetValue(evolutionPerk.EvolutionPerkId, out var nextPerk))
                            {
                                evolutionPerk = nextPerk;
                            }
                            else
                            {
                                break;
                            }
                        }

                        displayPerk = lastUnlocked;
                    }

                    // Set UI data
                    tempCareerRankData.Title = displayPerk.Name;
                    tempCareerRankData.Description = displayPerk.Description;
                    tempCareerRankData.SP = displayPerk.SP;
                    tempCareerRankData.Level = level;
                    tempCareerRankData.MaxLevel = maxLevel;

                    upgrades.Upgrades.Add(tempCareerRankData);
                });

                // Serialize
                var json = JsonConvert.SerializeObject(upgrades);
                return json;
            };

            Game.GetWebView().UnlockUpgrade = (string id) =>
            {
                // Retrieve the perk data
                var perkData = Game.GetGameData().PerksDictionary[id];

                string stringId = string.Empty;
                int costSP = 0;
                bool nextEvolutionFound = false;
                if (perkData.FirstLevel)
                {
                    // Initialize the perk evolution data
                    Perk perkEvolutionData = perkData;

                    // Iterate through the perk evolutions
                    while (perkEvolutionData.EvolutionPerkId != null)
                    {
                        // Check if the current evolution is unlocked
                        if (!Game.GetSavedData().UnlockedUpgradePerksId.Contains(perkEvolutionData.StringId) && nextEvolutionFound == false)
                        {
                            nextEvolutionFound = true;
                            stringId = perkEvolutionData.StringId;
                            costSP = perkEvolutionData.SP;
                        }

                        // Find the next evolution data
                        Game.GetGameData().PerksDictionary.TryGetValue(perkEvolutionData.EvolutionPerkId, out var tempPerkEvolutionData);

                        // Break the loop if the next evolution does not exist
                        if (tempPerkEvolutionData == null)
                            break;

                        // Update the perk evolution data
                        perkEvolutionData = tempPerkEvolutionData;
                    }
                }

                // Check if the player can buy it
                if (stringId == string.Empty)
                    return -1;

                if (costSP > Game.GetSavedData().SpartanPoint)
                    return -2; // Error not enough SP

                // Unlock
                Game.GetSavedData().UnlockedUpgradePerksId.Add(stringId);
                Game.GetSavedData().SpartanPoint -= (uint)costSP;
                Save.SaveToBinary(Game.GetSavedData());

                AnalyticsManager.GetInstance().TrackEvent("upgrade_unlocked", new Dictionary<string, object>() {
                    { "rank", Game.GetSavedData().Rank },
                    { "price_sp", costSP },
                    { "remaining_sp", Game.GetSavedData().SpartanPoint },
                    { "upgrade_id", stringId }
                });

                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.YOU_KNOW_HOW_EXPENSIVE_THIS_GEAR_IS_SON);
                return 0;
            };
        }

        public override void UnloadContent()
        {
            _contentManager.Dispose();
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
