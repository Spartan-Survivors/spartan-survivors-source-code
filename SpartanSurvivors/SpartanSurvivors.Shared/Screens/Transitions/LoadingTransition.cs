using BathrobeCore.Screens.Transitions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SpartanSurvivors.Shared.Screens.Transitions
{
    public class LoadingTransition : Transition
    {
        private SpriteBatch _spriteBatch;
        private GameMain Game;

        private readonly ContentManager _contentManager;
        private readonly GraphicsDevice _graphicsDevice;
        private Texture2D _splashScreen;
        private Rectangle _logoRect;

        public LoadingTransition(GameMain game, GraphicsDevice graphicsDevice)
            : base(0f)
        {
            Game = game;
            game.GetWebView().SendGoTo("/loading");

            _spriteBatch = new SpriteBatch(graphicsDevice);
            _graphicsDevice = graphicsDevice;
            _contentManager = new ContentManager(game.Services) { RootDirectory = game.Content.RootDirectory };

            _splashScreen = ResourceManager.GetInstance().LoadTexture2D(_contentManager, graphicsDevice, ResourceManager.SPLASH_LOGO);
        }

        public override void Dispose()
        {
            _contentManager.Dispose();
        }

        public override void Draw(GameTime gameTime)
        {
            Game.PreDraw();
            Game.PostDraw(_spriteBatch);

            // Get the screen width and height
            int screenWidth = _graphicsDevice.Viewport.Width;
            int screenHeight = _graphicsDevice.Viewport.Height;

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