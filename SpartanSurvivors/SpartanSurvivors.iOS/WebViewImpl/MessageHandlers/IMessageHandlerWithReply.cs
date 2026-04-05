using Foundation;
using SpartanSurvivors.Shared;
using System;
using UIKit;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class IMessageHandlerWithReply : UIView, IWKScriptMessageHandlerWithReply
    {
        protected SSWebView _webView;

        public IMessageHandlerWithReply(SSWebView webView)
        {
            _webView = webView;
        }

        public void DidReceiveScriptMessage(WKUserContentController userContentController, WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            Action(message, replyHandler);
        }

        public virtual void Action(WKScriptMessage message, Action<NSObject, NSString> replyHandler)
        {
            // Implement action here
        }
    }
}

