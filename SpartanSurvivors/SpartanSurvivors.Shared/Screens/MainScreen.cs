using BathrobeCore.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SpartanSurvivors.Shared.Screens
{
    public class MainScreen : GameScreenExtended
    {
        private SpriteBatch _spriteBatch;
        private new GameMain Game => (GameMain)base.Game;

        private Texture2D _splashScreen;
        private Rectangle _logoRect;

        public MainScreen(GameMain game) : base(game)
        {
            game.GetWebView().SendGoTo("/menu");
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "MainMenu");

            game.GetGamePlatformAPI()?.UnlockAchievement(Achievement.THANKS_BATHROBE);
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _splashScreen = ResourceManager.GetInstance().LoadTexture2D(Content, GraphicsDevice, ResourceManager.SPLASH_LOGO);
        }

        public override void Update(GameTime gameTime)
        {

        }

        public override void Draw(GameTime gameTime)
        {
            Game.PreDraw();
            Game.PostDraw(_spriteBatch);

            // Get the screen width and height
            int screenWidth = GraphicsDevice.Viewport.Width;
            int screenHeight = GraphicsDevice.Viewport.Height;

            // Calculate sprite dimensions
            int spriteWidth = _splashScreen.Width;
            int spriteHeight = _splashScreen.Height;

            int textureWidth;
            int textureHeight;
            int xPosition;
            int yPosition;

#if TOOLKIT || TOOLKIT_GAME
            if (Global.RenderInMobile)
            {
                // Mobile: calculate the width based on the 9:16 aspect ratio
                textureWidth = (screenHeight * 9) / 16;
                textureHeight = screenHeight;
                xPosition = (screenWidth - textureWidth) / 2;
                yPosition = 0; // Always top-aligned
            }
            else
            {
#endif
                // Calculate the aspect ratio (16:9)
                float aspectRatio = 16.0f / 9.0f;

                // Start with width-based scaling
                textureWidth = screenWidth;
                textureHeight = (int)(screenWidth / aspectRatio);

                // If the height does not fill the screen, switch to height-based scaling
                if (textureHeight < screenHeight)
                {
                    textureHeight = screenHeight;
                    textureWidth = (int)(screenHeight * aspectRatio);
                }

                // Center the texture on the screen
                xPosition = (screenWidth - textureWidth) / 2;
                yPosition = (screenHeight - textureHeight) / 2;
#if TOOLKIT || TOOLKIT_GAME
            }
#endif

            // Set the logo rectangle with calculated dimensions
            _logoRect = new Rectangle(xPosition, yPosition, textureWidth, textureHeight);

            // Draw the sprite
            _spriteBatch.Begin();
            _spriteBatch.Draw(_splashScreen, _logoRect, Color.White);
            _spriteBatch.End();
        }
    }
}