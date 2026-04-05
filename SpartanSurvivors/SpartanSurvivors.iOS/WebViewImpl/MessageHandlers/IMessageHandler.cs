using SpartanSurvivors.Shared;
using UIKit;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class IMessageHandler : UIView, IWKScriptMessageHandler
    {
        protected SSWebView _webView;

        public IMessageHandler(SSWebView webView)
        {
            _webView = webView;
        }

        public void DidReceiveScriptMessage(WKUserContentController userContentController, WKScriptMessage message)
        {
            Action(message);
        }

        public virtual void Action(WKScriptMessage message)
        {
            // Implement action here
        }
    }
}

