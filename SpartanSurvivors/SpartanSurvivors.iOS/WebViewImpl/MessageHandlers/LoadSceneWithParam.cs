using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class LoadSceneWithParam : IMessageHandler
    {
        private class LoadSceneParams
        {
            public string name { get; set; }
            public string param { get; set; }
        }

        public LoadSceneWithParam(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (message.Body.ValueForKey(new Foundation.NSString("name")).ToString() is string name
                && message.Body.ValueForKey(new Foundation.NSString("param")).ToString() is string param)
            {
                _webView.LoadScene(name, param);
            }
        }
    }
}

