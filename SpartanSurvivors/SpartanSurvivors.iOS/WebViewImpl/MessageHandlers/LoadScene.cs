using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class LoadScene : IMessageHandler
    {
        public LoadScene(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (message.Body.ValueForKey(new Foundation.NSString("name")).ToString() is string name)
            {
                _webView.LoadScene(name, null);
            }
        }
    }
}

