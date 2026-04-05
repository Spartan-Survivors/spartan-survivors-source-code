using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class ForceUpdateHUD : IMessageHandler
    {
        public ForceUpdateHUD(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.ForceUpdateHUD();
        }
    }
}

