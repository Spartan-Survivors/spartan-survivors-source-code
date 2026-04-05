using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class SkipLevelUp : IMessageHandler
    {
        public SkipLevelUp(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.SkipLevelUp();
        }
    }
}

