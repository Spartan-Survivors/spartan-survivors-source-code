using BathrobeCore.Input;
using BathrobeCore.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Helpers.SaveData;

namespace SpartanSurvivors.Shared.Screens
{
    public class CustomGameScreen : GameScreenExtended
    {
        private readonly ContentManager _contentManager;
        private SpriteBatch _spriteBatch;

        private new GameMain Game => (GameMain)base.Game;

        public CustomGameScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/customGame");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "CustomGame");

            _contentManager = new ContentManager(game.Services) { RootDirectory = game.Content.RootDirectory };

            game.GetWebView().GetCustomGame = () =>
            {
                var save = game.GetSavedData();
                return JsonConvert.SerializeObject(new CustomGameUIData(
                    save.CustomGameEnabled,
                    save.CustomGameWeapon,
                    save.CustomGamePerk,
                    save.CustomGameShield,
                    save.CustomGameSpeed,
                    save.CustomGameLevelUpAuto,
                    save.CustomGameEndless,
                    save.CustomGameEndlessPowerCycle
                ));
            };
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            base.LoadContent();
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
            Game.LoadLevelsMenu();
        }
    }
}
