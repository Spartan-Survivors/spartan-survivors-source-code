using BathrobeCore.Input;
using BathrobeCore.Screens;
using BathrobeCore.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpartanSurvivors.Shared.Helpers;
using System.Linq;

namespace SpartanSurvivors.Shared.Screens
{
    public class SplashScreen : GameScreenExtended
    {
        private SpriteBatch _spriteBatch;
        private new GameMain Game => (GameMain)base.Game;

        private Texture2D _splashScreen;
        private Rectangle _logoRect;
        public double _timer;

        public SplashScreen(GameMain game) : base(game)
        {
            AnalyticsManager.GetInstance().TrackEvent("open_screen", "SplashScreen");
        }

        public override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _splashScreen = ResourceManager.GetInstance().LoadTexture2D(Content, GraphicsDevice, ResourceManager.SPLASH_LOGO);
        }

        public override void Update(GameTime gameTime)
        {
            _timer += gameTime.ElapsedGameTime.TotalSeconds;
            if (_timer >= 2.5 && Game.GetWebView().IsLoaded() && (Game.GetGamePlatformAPI() == null || Game.GetGamePlatformAPI().IsLogin() == true))
                GoToMainMenu();

            // Skip
            var keyboardStateExtended = KeyboardExtended.GetState();
            if (keyboardStateExtended.WasKeyPressed(Keys.Escape) && Game.GetWebView().IsLoaded())
                GoToMainMenu();
        }

        private void GoToMainMenu()
        {
            var savedData = Game.GetSavedData();
            string cursorPath = Game.GetGameData().Garbage.CustomCursor.Replace(WebView.WEBVIEW_FOLDER_PATH, "./");
            bool isCustomCursorEnabled = SettingsManager.GetInstance().GetSettings().IsCustomCursorEnabled;

#if TOOLKIT_GAME
            Game.GetWebView().SendInit(isCustomCursorEnabled, cursorPath, savedData.CustomGameEnabled, !Global.RenderInMobile, (int)Global.InputType, savedData.CurrentLevel, Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList().Count);
#else
#if ANDROID || IOS
            Game.GetWebView().SendInit(isCustomCursorEnabled, cursorPath, savedData.CustomGameEnabled, false, (int)Global.InputType, savedData.CurrentLevel, Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList().Count);
#else
            Game.GetWebView().SendInit(isCustomCursorEnabled, cursorPath, savedData.CustomGameEnabled, true, (int)Global.InputType, savedData.CurrentLevel, Game.GetGameData().Scenes.Where(x => x.Draft == false).ToList().Count);
#endif
#endif
            Game.LoadMainMenu();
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
