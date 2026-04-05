using System;

namespace SpartanSurvivors.Shared.Helpers
{
    public class GraphicsHelper
    {
        public static void ApplyFullScreen(GameBase game, bool firstLaunch = false)
        {
            game.GetGraphicsDeviceManager().IsFullScreen = SettingsManager.GetInstance().GetSettings().Fullscreen;
            game.GetGraphicsDeviceManager().ApplyChanges();

            // Force refresh to avoid issues when toggling fullscreen mode
            if (!firstLaunch)
            {
                game.GetGraphicsDeviceManager().IsFullScreen = !SettingsManager.GetInstance().GetSettings().Fullscreen;
                game.GetGraphicsDeviceManager().ApplyChanges();

                game.GetGraphicsDeviceManager().IsFullScreen = SettingsManager.GetInstance().GetSettings().Fullscreen;
                game.GetGraphicsDeviceManager().ApplyChanges();
            }
        }

        public static void UpdateFrameRateTarget(GameBase game)
        {
            // Enable VSync
            game.GetGraphicsDeviceManager().SynchronizeWithVerticalRetrace = true;

            // Cap the FPS to 60
            game.IsFixedTimeStep = true;
            game.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);

            // Apply the changes
            game.GetGraphicsDeviceManager().ApplyChanges();
        }
    }
}
