using SpartanSurvivors.Shared;
using SpartanSurvivors.Windows.WebViewImpl;
using System;

namespace SpartanSurvivors.Windows
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            AnalyticsManager.PLATFORM = "ITCHIO";

            // Start the game
            WindowsWebView webView = new WindowsWebView();

            using var game = new GameMain(webView, null);
            webView.Initialize(game.Window);

            game.Run();
        }
    }
}