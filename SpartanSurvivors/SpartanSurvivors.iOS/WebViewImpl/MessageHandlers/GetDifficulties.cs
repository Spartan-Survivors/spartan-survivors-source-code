using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetDifficulties : IMessageHandlerWithReply
    {
        public GetDifficulties(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            string difficulties = _webView.GetDifficulties();
            replyHandler(FromObject(difficulties), null);
        }
    }
}
