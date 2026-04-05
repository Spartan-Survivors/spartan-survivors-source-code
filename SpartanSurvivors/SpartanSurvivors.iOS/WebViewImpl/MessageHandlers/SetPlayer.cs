using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class SetPlayer : IMessageHandler
    {
        public SetPlayer(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (message.Body.ValueForKey(new Foundation.NSString("id")).ToString() is string id)
            {
                _webView.SetPlayer(id);
            }
        }
    }
}
