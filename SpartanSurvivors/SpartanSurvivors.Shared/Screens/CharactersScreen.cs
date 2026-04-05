using BathrobeCore.Input;
using BathrobeCore.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpartanSurvivors.Shared.Screens
{
    public class CharactersScreen : GameScreenExtended
    {
        private SpriteBatch _spriteBatch;

        private new GameMain Game => (GameMain)base.Game;

        public CharactersScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/characters");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "Characters");
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            base.LoadContent();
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
