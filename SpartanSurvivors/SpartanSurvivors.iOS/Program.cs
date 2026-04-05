using Foundation;
using SpartanSurvivors.iOS.WebViewImpl;
using SpartanSurvivors.Shared;
using System;
using UIKit;
using WebKit;
using Xamarin.Essentials;

namespace SpartanSurvivors.iOS
{
    [Register("AppDelegate")]
    internal class Program : UIApplicationDelegate
    {
        private static GameMain game;

        UIWindow _window;
        WebViewController _viewController;
        private DateTime _pauseTimestamp;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            UIApplication.Main(args, null, typeof(Program));
        }

        public override void FinishedLaunching(UIApplication app)
        {
            UIApplication.SharedApplication.IdleTimerDisabled = true;

            game = new GameMain();
            /*game.Share = async (string title, string path) =>
            {
                await Share.RequestAsync(new ShareFileRequest
                {
                    Title = title,
                    File = new ShareFile(path)
                });
            };*/
            game.Run();

            var win = UIApplication.SharedApplication.Windows[0];
            win.TranslatesAutoresizingMaskIntoConstraints = true;

            var subviews = win.Subviews;
            subviews[0].TranslatesAutoresizingMaskIntoConstraints = true;

            var webView = new WKWebView(subviews[0].Frame, new WKWebViewConfiguration());

            webView.ScrollView.ScrollEnabled = false;
            webView.ScrollView.ContentInsetAdjustmentBehavior = UIScrollViewContentInsetAdjustmentBehavior.Never;
            subviews[0].Add(webView);

            game.SetWebView(new iOSWebView(webView));
        }

        public override void WillEnterForeground(UIApplication uiApplication)
        {
            base.WillEnterForeground(uiApplication);
            _pauseTimestamp = DateTime.Now;
            if (game != null)
                game.SetIsActive(false);
        }

        public override void OnActivated(UIApplication uiApplication)
        {
            base.OnActivated(uiApplication);
            var pauseDuration = DateTime.Now - _pauseTimestamp;
            if (pauseDuration.TotalHours > 1)
                if (game != null)
                    game.ResetAnalyticsSessionId();
        }
    }
}
