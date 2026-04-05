using SpartanSurvivors.Shared;
using SpartanSurvivors.Windows.WebViewImpl;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpartanSurvivors.Windows
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            AnalyticsManager.PLATFORM = "STEAM";

            // Start the game
            WindowsWebView webView = new WindowsWebView();
            Steamworks steamworks = new();

            if (!steamworks.Initialize())
                return;

            using var game = new GameMain(webView, steamworks);
            webView.Initialize(game.Window);

            game.Run();
        }
    }
}