using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetPlayers : IMessageHandlerWithReply
    {
        public GetPlayers(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            string players = _webView.GetPlayers();
            replyHandler(FromObject(players), null);
        }
    }
}
