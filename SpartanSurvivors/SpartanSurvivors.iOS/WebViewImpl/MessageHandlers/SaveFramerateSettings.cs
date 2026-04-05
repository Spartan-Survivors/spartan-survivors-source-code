using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class SaveFramerateSettings : IMessageHandler
    {
        public SaveFramerateSettings(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (int.TryParse(message.Body.ValueForKey(new Foundation.NSString("framerate")).ToString(), out int framerate))
            {
                _webView.SaveFramerateSettings(framerate);
            }
        }
    }
}

