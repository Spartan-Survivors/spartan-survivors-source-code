using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetLevels : IMessageHandlerWithReply
    {
        public GetLevels(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            string levels = _webView.GetLevels();
            replyHandler(FromObject(levels), null);
        }
    }
}

