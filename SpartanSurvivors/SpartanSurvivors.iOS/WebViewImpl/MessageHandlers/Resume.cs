using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class Resume : IMessageHandler
    {
        public Resume(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.Resume();
        }
    }
}

