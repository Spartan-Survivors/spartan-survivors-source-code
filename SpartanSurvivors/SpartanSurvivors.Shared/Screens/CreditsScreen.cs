using BathrobeCore.Input;
using BathrobeCore.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpartanSurvivors.Shared.Screens
{
    public class CreditsScreen : GameScreenExtended
    {
        private readonly ContentManager _contentManager;
        private SpriteBatch _spriteBatch;

        private new GameMain Game => (GameMain)base.Game;

        public CreditsScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/credits");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "Credits");

            _contentManager = new ContentManager(game.Services) { RootDirectory = game.Content.RootDirectory };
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
            Game.LoadMainMenu();
        }
    }
}
