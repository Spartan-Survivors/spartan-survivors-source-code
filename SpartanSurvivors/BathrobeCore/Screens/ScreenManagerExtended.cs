using BathrobeCore.Screens.Transitions;
using Microsoft.Xna.Framework;

namespace BathrobeCore.Screens
{
    public class ScreenManagerExtended : SimpleDrawableGameComponent
    {
        private ScreenExtended _activeScreen;

        private Transition _activeTransition;

        private bool _InTransition = false;

        public void LoadScreen(ScreenExtended screen, Transition transition)
        {
            if (_activeTransition == null)
            {
                _activeTransition = transition;
                _activeTransition.StateChanged += delegate
                {
                    LoadScreen(screen);
                };
                _activeTransition.Completed += delegate
                {
                    _activeTransition.Dispose();
                    _activeTransition = null;
                };
            }
        }

        public async void LoadScreenAsync(ScreenExtended screen, Transition transition)
        {
            if (_activeTransition == null)
            {
                _InTransition = true;
                _activeTransition = transition;

                // Wait with the transition scene during LoadScreen
                await LoadScreenAsync(screen);

                _activeTransition.Dispose();
                _activeTransition = null;
                _InTransition = false;
            }
        }

        public void LoadScreen(ScreenExtended screen)
        {
            _activeScreen?.UnloadContent();
            _activeScreen?.Dispose();
            screen.ScreenManager = this;
            screen.Initialize();
            screen.LoadContent();
            _activeScreen = screen;
        }

        public async Task LoadScreenAsync(ScreenExtended screen)
        {
            // Unload existing scene
            _activeScreen?.UnloadContent();
            _activeScreen?.Dispose();
            _activeScreen = null;

            // Load new scene async (not per frame)
            screen.ScreenManager = this;
            screen.Initialize();
            screen.LoadContent();
            await screen.LoadContentAsync();

            // Active the scene
            _activeScreen = screen;
        }

        public override void Initialize()
        {
            base.Initialize();
            _activeScreen?.Initialize();
        }

        protected override void LoadContent()
        {
            base.LoadContent();
            _activeScreen?.LoadContent();
        }

        protected override void UnloadContent()
        {
            base.UnloadContent();
            _activeScreen?.UnloadContent();
        }

        public override void Update(GameTime gameTime)
        {
            if (!_InTransition)
                _activeScreen?.Update(gameTime);
            else
                _activeTransition?.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {

            if (!_InTransition)
                _activeScreen?.Draw(gameTime);
            else
                _activeTransition?.Draw(gameTime);
        }

        public void SetInTransition(bool inTransition)
        {
            _InTransition = inTransition;
        }
    }
}