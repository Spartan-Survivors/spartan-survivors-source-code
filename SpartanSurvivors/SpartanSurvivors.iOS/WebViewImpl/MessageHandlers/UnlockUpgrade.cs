using Foundation;
using SpartanSurvivors.Shared;
using System;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class UnlockUpgrade : IMessageHandlerWithReply
    {
        public UnlockUpgrade(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            var id = message.Body.ValueForKey(new NSString("id")).ToString();

            int resCode = _webView.UnlockUpgrade(id);
            replyHandler(FromObject(resCode), null);
        }
    }
}
