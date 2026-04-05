using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class ResetSave : IMessageHandler
    {
        public ResetSave(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            _webView.ResetSave();
        }
    }
}
