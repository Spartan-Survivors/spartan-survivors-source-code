using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class GetRewardLevelUp : IMessageHandler
    {
        private class GetRewardLevelUpParams
        {
            public int index { get; set; }
        }

        public GetRewardLevelUp(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (int.TryParse(message.Body.ValueForKey(new Foundation.NSString("index")).ToString(), out int index))
            {
                _webView.GetRewardLevelUp(index);
            }
        }
    }
}

