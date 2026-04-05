using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class MovePlayer : IMessageHandler
    {
        public MovePlayer(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (int.TryParse(message.Body.ValueForKey(new Foundation.NSString("x")).ToString(), out int dirX)
                && int.TryParse(message.Body.ValueForKey(new Foundation.NSString("y")).ToString(), out int dirY)
                && int.TryParse(message.Body.ValueForKey(new Foundation.NSString("speed")).ToString(), out int speed))
            {
                if (_webView.MovePlayer != null)
                    _webView.MovePlayer(dirX, dirY, speed);
            }
        }
    }
}

