using SpartanSurvivors.Shared;
using System.Text.Json;
using AndroidWebkit = Android.Webkit;
using Color = Android.Graphics.Color;

namespace SpartanSurvivors.Android.WebViewImpl
{
    public class AndroidWebView : SSWebView
    {
        private AndroidWebkit.WebView _webview;
        private Activity1 _activity;

        public AndroidWebView(AndroidWebkit.WebView webView, Activity1 activity1)
        {
            _webview = webView;
            _activity = activity1;

            // Settings
            _webview.Settings.JavaScriptEnabled = true;
            _webview.SetBackgroundColor(Color.Transparent);
            _webview.Settings.SetSupportZoom(false);

            // Interface
            _webview.AddJavascriptInterface(new AndroidWebViewInterface(webView.Context, this), "Game");

            _isLoaded = true;
        }

        public override bool Load(string path)
        {
            _activity.RunOnUiThread(() =>
            {
                _webview.RequestFocus();
                _webview.LoadUrl("file:///android_asset/" + path);
            });
            return true;
        }

        public override void Focus()
        {
            _activity.RunOnUiThread(() =>
            {
                _webview.RequestFocus();
            });
        }

        public override void CustomEvent(string name)
        {
            _activity.RunOnUiThread(() =>
            {
                string jsCode = "(function() { window.dispatchEvent(new CustomEvent('" + name + "')); })();";
                _webview.EvaluateJavascript(jsCode, null);
            });
        }

        public override void CustomEvent(string name, object detail)
        {
            _activity.RunOnUiThread(() =>
            {
                string jsCode = "(function() { window.dispatchEvent(new CustomEvent('" + name + "', { detail: " + JsonSerializer.Serialize(detail) + "})); })();";
                _webview.EvaluateJavascript(jsCode, null);
            });
        }
    }
}
