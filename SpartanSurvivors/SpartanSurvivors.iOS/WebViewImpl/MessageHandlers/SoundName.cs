using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class PlaySound : IMessageHandler
    {
        public PlaySound(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (message.Body.ValueForKey(new Foundation.NSString("name")).ToString() is string name)
            {
                _webView.PlaySound(name);
            }
        }
    }
}
