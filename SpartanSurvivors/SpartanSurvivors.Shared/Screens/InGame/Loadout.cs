using BathrobeCore.ECS;
using BathrobeCore.UI;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Structs;
using System.Linq;

namespace SpartanSurvivors.Shared.Screens.InGame
{
    public struct LoadoutData
    {
        public string? Img { get; set; } = null;
        public string? WeaponId { get; set; } = null;
        public bool IsHuman { get; set; } = false;
        public bool IsCovenant { get; set; } = false;

        public LoadoutData(string? img, string? weaponId = null, bool isHuman = false, bool isCovenant = false)
        {
            Img = img;
            WeaponId = weaponId;
            IsHuman = isHuman;
            IsCovenant = isCovenant;
        }
    }

    public struct LoadoutStruct
    {
        public LoadoutData[] Weapons { get; set; }
        public LoadoutData[] Perks { get; set; }

        public LoadoutStruct(Player player)
        {
            Weapons = new LoadoutData[player.WeaponLimit];
            Perks = new LoadoutData[player.PerkLimit];
        }
    }

    public class Loadout
    {
        private GameMain Game { get; }
        private InGameScreen InGame { get; }

        private Player _player;
        private Entity _playerEntity;
        private LoadoutStruct _loadoutData;

        public Loadout(GameMain game, InGameScreen inGame, Player player, Entity playerEntity)
        {
            Game = game;
            InGame = inGame;

            // Initialize
            _player = player;
            _playerEntity = playerEntity;
            _loadoutData = new LoadoutStruct(_player);
        }

        public LoadoutStruct Generate()
        {
            // Data
            int index = 0;
            string evolutionId = null;
            string sprite = "";
            string id = "";
            bool isHuman = false;
            bool isCovenant = false;

            // Update weapons
            var weaponManager = _playerEntity.Get<WeaponComponentManager>();
            var firstLevelWeapons = weaponManager.AllFirstLevel();

            firstLevelWeapons.ForEach(weapon =>
            {
                evolutionId = weapon.Data.EvolutionWeaponId;
                sprite = weapon.Data.Sprite;
                id = weapon.Data.StringId;
                isHuman = weapon.Data.IsHuman;
                isCovenant = weapon.Data.IsCovenant;

                do
                {
                    if (weaponManager.Has(evolutionId))
                    {
                        var evolutionWeapon = weaponManager.Get(evolutionId);

                        evolutionId = evolutionWeapon.Data.EvolutionWeaponId;
                        sprite = evolutionWeapon.Data.Sprite;
                        id = evolutionWeapon.Data.StringId;
                        isHuman = evolutionWeapon.Data.IsHuman;
                        isCovenant = evolutionWeapon.Data.IsCovenant;
                    }
                    else
                        evolutionId = null;
                } while (evolutionId != null);

                if (index >= 0 && index < _loadoutData.Weapons.Length)
                    _loadoutData.Weapons[index] = new LoadoutData(
                        (sprite ?? "").Replace(WebView.WEBVIEW_FOLDER_PATH, "./"),
                        id,
                        isHuman,
                        isCovenant
                    );
                index++;
            });

            // Update perks
            var perkManager = _playerEntity.Get<PerkComponentManager>();
            var firstLevelPerks = perkManager.AllFirstLevel().Where(x => !x.Data.Upgrade).ToList();

            index = 0;
            evolutionId = null;
            sprite = "";
            id = "";

            firstLevelPerks.ForEach(perk =>
            {
                evolutionId = perk.Data.EvolutionPerkId;
                sprite = perk.Data.Sprite;
                id = perk.Data.StringId;

                do
                {
                    if (perkManager.Has(evolutionId))
                    {
                        var evolutionperk = perkManager.Get(evolutionId);

                        evolutionId = evolutionperk.Data.EvolutionPerkId;
                        sprite = evolutionperk.Data.Sprite;
                        id = evolutionperk.Data.StringId;
                    }
                    else
                        evolutionId = null;
                } while (evolutionId != null);

                if (index >= 0 && index < _loadoutData.Perks.Length)
                    _loadoutData.Perks[index] = new LoadoutData((sprite ?? "").Replace(WebView.WEBVIEW_FOLDER_PATH, "./"), id);
                index++;
            });

            // Return
            return _loadoutData;
        }

        public LoadoutStruct GetLoadoutData()
        {
            return _loadoutData;
        }
    }
}
