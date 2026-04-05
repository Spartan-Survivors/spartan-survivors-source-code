using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class Exit : IMessageHandler
    {
        public Exit(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.Exit();
        }
    }
}
