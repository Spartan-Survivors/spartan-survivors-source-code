using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class ResetUpgrades : IMessageHandlerWithReply
    {
        public ResetUpgrades(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            int sp = _webView.ResetUpgrades();
            replyHandler(FromObject(sp), null);
        }
    }
}
