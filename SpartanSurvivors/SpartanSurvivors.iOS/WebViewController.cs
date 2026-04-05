using UIKit;
using WebKit;

namespace SpartanSurvivors.iOS
{
    public class WebViewController : UIViewController, IWKNavigationDelegate
    {
        WKWebView _webView;

        public WebViewController()
        {

        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();

            // Setup WKWebView
            var config = new WKWebViewConfiguration();

            _webView = new WKWebView(View.Frame, new WKWebViewConfiguration());
            //_webView.NavigationDelegate = this;
            //_webView.ScrollView.ContentInsetAdjustmentBehavior = UIScrollViewContentInsetAdjustmentBehavior.Never;

            View.AddSubview(_webView);
        }

        public WKWebView GetWebView()
        {
            return _webView;
        }
    }
}

