using SpartanSurvivors.Shared;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl.MessageHandlers
{
    public class SaveMusicVolumeSettings : IMessageHandler
    {
        public SaveMusicVolumeSettings(SSWebView webView) : base(webView)
        {

        }

        public override void Action(WKScriptMessage message)
        {
            if (int.TryParse(message.Body.ValueForKey(new Foundation.NSString("volume")).ToString(), out int volume))
            {
                _webView.SaveMusicVolumeSettings(volume);
            }
        }
    }
}

