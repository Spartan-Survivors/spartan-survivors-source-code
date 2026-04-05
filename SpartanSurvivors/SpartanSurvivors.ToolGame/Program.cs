using SpartanSurvivors.Shared;
using SpartanSurvivors.ToolGame.WebViewImpl;
using System;

namespace SpartanSurvivors.ToolGame
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            string firstArgument = args.Length > 0 ? args[0] : "Content/Game.xml";
            string secondArgument = args.Length > 1 ? args[1] : "Content/";
            string thirdArgument = args.Length > 2 ? args[2] : "";
            bool fourthArgument = args.Length > 3 ? (args[3] == "true") : false;

            WindowsWebView webView = new();

            using var game = new GameMain(webView, null, firstArgument, secondArgument, thirdArgument);
            webView.Initialize(game.Window, secondArgument);
            game.Run();
        }
    }
}
