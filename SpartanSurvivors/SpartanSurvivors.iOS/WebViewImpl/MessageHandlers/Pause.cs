using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class Pause : IMessageHandler
    {
        public Pause(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.Pause();
        }
    }
}

