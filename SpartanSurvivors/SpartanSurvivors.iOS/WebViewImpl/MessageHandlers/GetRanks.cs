using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetRanks : IMessageHandlerWithReply
    {
        public GetRanks(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            string levels = _webView.GetRanks();
            replyHandler(FromObject(levels), null);
        }
    }
}

