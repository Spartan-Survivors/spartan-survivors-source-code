using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Webkit;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Android.WebViewImpl;
using SpartanSurvivors.Shared;
using System;

namespace SpartanSurvivors.Android
{
    [Activity(
        Label = "@string/app_name",
        MainLauncher = true,
        Icon = "@mipmap/ic_launcher",
        AlwaysRetainTaskState = true,
        LaunchMode = LaunchMode.SingleInstance,
        ScreenOrientation = ScreenOrientation.Portrait,
        ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.UiMode | ConfigChanges.SmallestScreenSize)]
    public class Activity1 : AndroidGameActivity
    {
        private GameMain _game;
        private View _view;
        private WebView _webview;
        private DateTime _pauseTimestamp;

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            ActivityManager activityManager = (ActivityManager)GetSystemService(ActivityService);

            Window.Attributes.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
            HideSystemUI();

            // Webview
            _webview = new WebView(this);

            // Game
            _game = new GameMain(new AndroidWebView(_webview, this), "Content/Game.xml", "Content", "", activityManager.IsLowRamDevice);
            _view = _game.Services.GetService(typeof(View)) as View;

            MyFrameLayout frameLayout = new MyFrameLayout(this);

            frameLayout.AddView(_view);
            frameLayout.AddView(_webview);

            SetContentView(frameLayout);
            _game.Run();
        }

        protected override void OnResume()
        {
            base.OnResume();

            // When we resume (which also seems to happen on startup), hide the system UI to go to full screen mode.
            HideSystemUI();

            var pauseDuration = DateTime.Now - _pauseTimestamp;
            if (pauseDuration.TotalHours > 1)
                if (_game != null)
                    _game.ResetAnalyticsSessionId();
        }

        protected override void OnPause()
        {
            base.OnPause();
            _pauseTimestamp = DateTime.Now;
            if (_game != null)
                _game.SetIsActive(false);
        }

        protected override void OnStop()
        {
            base.OnStop();
            _pauseTimestamp = DateTime.Now;
            if (_game != null)
                _game.SetIsActive(false);
        }

        private void HideSystemUI()
        {
            View decorView = Window.DecorView;
            var uiOptions = (int)decorView.SystemUiVisibility;
            var newUiOptions = (int)uiOptions;

            newUiOptions |= (int)SystemUiFlags.LowProfile;
            newUiOptions |= (int)SystemUiFlags.Fullscreen;
            newUiOptions |= (int)SystemUiFlags.HideNavigation;
            newUiOptions |= (int)SystemUiFlags.ImmersiveSticky;

            decorView.SystemUiVisibility = (StatusBarVisibility)newUiOptions;

            Immersive = true;
        }
    }
}
