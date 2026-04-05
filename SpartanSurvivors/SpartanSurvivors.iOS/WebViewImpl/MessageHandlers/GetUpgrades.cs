using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetUpgrades : IMessageHandlerWithReply
    {
        public GetUpgrades(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            string levels = _webView.GetUpgrades();
            replyHandler(FromObject(levels), null);
        }
    }
}
