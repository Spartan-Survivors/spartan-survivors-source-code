using BathrobeCore.ECS;
using BathrobeCore.UI;
using SpartanSurvivors.Shared.Components;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpartanSurvivors.Shared.Screens.InGame
{
    public struct LevelUpReward
    {
        public string Id { get; set; }
        public string Img { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public LevelUpReward(string id, string img, string name, string desc)
        {
            Id = id;
            Img = img;
            Name = name;
            Description = desc;
        }
    };

    public class LevelUp
    {
        private List<LevelUpReward> _levelUpRewards;

        private GameMain Game { get; }
        private InGameScreen InGame { get; }
        private Entity _playerEntity;

        public LevelUp(GameMain game, InGameScreen inGame, Entity player)
        {
            Game = game;
            InGame = inGame;
            _playerEntity = player;
        }

        public void PickRandomRewards()
        {
            // Random
            var playerData = InGame.GetPlayerData();
            var weaponManager = _playerEntity.Get<WeaponComponentManager>();
            var perkManager = _playerEntity.Get<PerkComponentManager>();

            var gameData = Game.GetGameData();
            var gameSavedData = Game.GetSavedData();

            // Get player weapons & perks
            var playerIds = weaponManager.All().Select(w => w.Data.StringId).ToList()
                .Concat(perkManager.All().Select(w => w.Data.StringId).ToList());

            var playerWeaponsFirstLevelCount = weaponManager.All().Where(x => x.Data.FirstLevel == true).Count();
            var playerWeapons = weaponManager.All().ToList();

            var playerPerksFirstLevelCount = perkManager.All().Where(w => w.Data.FirstLevel == true && !w.Data.Upgrade).Count();
            var playerPerks = perkManager.All().Where(w => !w.Data.Upgrade).ToList();

            // Get all weapons and perks
            var allWeapons = playerWeaponsFirstLevelCount >= InGame.GetPlayerData().WeaponLimit ? [] : gameData.Weapons.Where
                (w => w.FirstLevel && gameData.DefaultWeapons.Contains(w.StringId)
                    || w.FirstLevel && gameSavedData.UnlockedWeaponsId.Contains(w.StringId)).Select(w => w.StringId).ToList();

            if (playerData.WeaponLimit == 0)
                allWeapons = [];

            var allPerks = playerPerksFirstLevelCount >= InGame.GetPlayerData().PerkLimit ? [] : gameData.Perks.Where(
                    w => w.FirstLevel && !w.Upgrade && gameData.DefaultPerks.Contains(w.StringId)
                    || w.FirstLevel && gameSavedData.UnlockedPerksId.Contains(w.StringId)).Select(w => w.StringId).ToList();

            if (playerData.PerkLimit == 0)
                allPerks = [];

            // Remove forbidden weapons
            if (InGame.GetPlayerData().ForbiddenWeapon != null)
                allWeapons = allWeapons.Except(new List<string> { InGame.GetPlayerData().ForbiddenWeapon }).ToList();

            // Remove forbidden perks
            if (InGame.GetPlayerData().ForbiddenPerk != null)
                allPerks = allPerks.Except(new List<string> { InGame.GetPlayerData().ForbiddenPerk }).ToList();

            var ids = allWeapons.Concat(allPerks).ToList();

            // Final list
            var finalIdsList = ids.Except(playerIds).ToList();

            // Get only weapons the player doesn't have
            for (int i = 0; i < playerWeapons.Count; ++i)
            {
                var evolutionId = playerWeapons[i].Data.EvolutionWeaponId;
                if (evolutionId != null && evolutionId != string.Empty && !weaponManager.Has(evolutionId))
                    finalIdsList.Add(evolutionId);
            }

            // Get only perks the player doesn't have
            for (int i = 0; i < playerPerks.Count; ++i)
            {
                var evolutionId = playerPerks[i].Data.EvolutionPerkId;
                if (evolutionId != null && evolutionId != string.Empty && !perkManager.Has(evolutionId))
                    finalIdsList.Add(evolutionId);
            }

            _levelUpRewards = new List<LevelUpReward>();
            AddLevelUpRewardToList(finalIdsList);
            AddLevelUpRewardToList(finalIdsList);
            AddLevelUpRewardToList(finalIdsList);

            if (playerData.WeaponLimit >= 5 && playerData.PerkLimit >= 5 && _levelUpRewards.Count == 0)
                Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.RECLAIMER);
        }

        private void AddLevelUpRewardToList(List<string> finalIdsList)
        {
            if (finalIdsList.Count > 0)
            {
                var rand = new Random().Next(0, finalIdsList.Count);

                string stringId = "";
                string name = "";
                string desc = "";
                string sprite = "";

                if (Game.GetGameData().WeaponsDictionary.TryGetValue(finalIdsList[rand], out var weaponData))
                {
                    stringId = weaponData.StringId;
                    name = weaponData.Name;
                    desc = weaponData.Description;
                    sprite = weaponData.Sprite;
                }
                else
                {
                    if (Game.GetGameData().PerksDictionary.TryGetValue(finalIdsList[rand], out var perkData))
                    {
                        stringId = perkData.StringId;
                        name = perkData.Name;
                        desc = perkData.Description;
                        sprite = perkData.Sprite;
                    }
                }

                finalIdsList.RemoveAt(rand);
                _levelUpRewards.Add(new LevelUpReward(stringId, sprite.Replace(WebView.WEBVIEW_FOLDER_PATH, "./"), name, desc));
            }
        }

        public void GiveWeaponOrPerk(int index)
        {
            if (index < _levelUpRewards.Count)
            {
                var weaponManager = _playerEntity.Get<WeaponComponentManager>();
                Game.GetGameData().WeaponsDictionary.TryGetValue(_levelUpRewards[index].Id, out var weaponData);
                if (weaponData != null)
                {
                    Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.I_NEED_A_WEAPON);

                    // If an evolution, disable the original
                    var playerWeapons = weaponManager.All().ToList();
                    var parent = playerWeapons.Find(w => w.Data.EvolutionWeaponId == _levelUpRewards[index].Id);
                    if (parent != null)
                        weaponManager.Attach(parent.Data.StringId, new WeaponComponent { Data = weaponData });
                    else
                        weaponManager.Attach(new WeaponComponent { Data = weaponData });

                    // Analytics
                    AnalyticsManager.GetInstance().TrackEvent("unlock_weapon", new Dictionary<string, object>() {
                        { "id", weaponData.StringId }, { "name", weaponData.Name }
                    });
                }
                else
                {
                    Game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.WERE_IT_SO_EASY);

                    var perkManager = _playerEntity.Get<PerkComponentManager>();
                    var perkData = Game.GetGameData().PerksDictionary[_levelUpRewards[index].Id];

                    perkManager.Attach(new PerkComponent { Data = perkData });

                    // If an evolution, disable the original
                    var playerPerks = perkManager.All().ToList();
                    var parent = playerPerks.Find(w => w.Data.EvolutionPerkId == _levelUpRewards[index].Id);
                    if (parent != null)
                        parent.Enabled = false;

                    perkManager.CalculateBonuses();

                    // Analytics
                    AnalyticsManager.GetInstance().TrackEvent("unlock_perk", new Dictionary<string, object>() {
                        { "id", perkData.StringId }, { "name", perkData.Name }
                    });
                }
            }
        }

        public List<LevelUpReward> GetRewards()
        {
            return _levelUpRewards;
        }
    }
}
