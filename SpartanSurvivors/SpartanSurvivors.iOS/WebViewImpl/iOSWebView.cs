using Foundation;
using SpartanSurvivors.iOS.WebViewImpl.MessageHandlers;
using SpartanSurvivors.Shared;
using System.IO;
using System.Text.Json;
using UIKit;
using WebKit;

namespace SpartanSurvivors.iOS.WebViewImpl;

public class iOSWebView : SSWebView
{
    private WKWebView _webView;

    public iOSWebView(WKWebView webView)
    {
        _webView = webView;

        _webView.Opaque = false;
        _webView.BackgroundColor = UIColor.Clear;
        _webView.ContentMode = UIViewContentMode.ScaleToFill;

        _webView.Configuration.UserContentController.AddScriptMessageHandler(new LoadScene(this), "loadScene");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new PlaySound(this), "playSound");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new LoadSceneWithParam(this), "loadSceneWithParam");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetLevels(this), WKContentWorld.Page, "getLevels");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetDifficulties(this), WKContentWorld.Page, "getDifficulties");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SetDifficulty(this), WKContentWorld.Page, "setDifficulty");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetPlayers(this), WKContentWorld.Page, "getPlayers");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SetPlayer(this), WKContentWorld.Page, "setPlayer");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetRanks(this), WKContentWorld.Page, "getRanks");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetUpgrades(this), WKContentWorld.Page, "getUpgrades");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new UnlockUpgrade(this), WKContentWorld.Page, "unlockUpgrade");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new ResetUpgrades(this), WKContentWorld.Page, "resetUpgrades");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetSettings(this), WKContentWorld.Page, "getSettings");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new MovePlayer(this), "movePlayer");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SaveVolumeSettings(this), "saveVolumeSettings");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SaveSoundVolumeSettings(this), "saveSoundVolumeSettings");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SaveMusicVolumeSettings(this), "saveMusicVolumeSettings");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SaveFramerateSettings(this), "saveFramerateSettings");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new Pause(this), "pause");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new Resume(this), "resume");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new Exit(this), "exit");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new ResetSave(this), "resetSave");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new ForceUpdateHUD(this), "forceUpdateHUD");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new SkipLevelUp(this), "skipLevelUp");
        _webView.Configuration.UserContentController.AddScriptMessageHandler(new GetRewardLevelUp(this), "getRewardLevelUp");

        _isLoaded = true;
    }

    public override bool Load(string path)
    {
        var url = Path.Combine(NSBundle.MainBundle.ResourcePath, path);
        var urlFolder = Path.Combine(NSBundle.MainBundle.ResourcePath, "Content/UI");
        _webView.LoadFileUrl(new NSUrl("file://" + url), new NSUrl("file://" + urlFolder));

        return true;
    }

    public override void CustomEvent(string name)
    {
        string jsCode = "(function() { window.dispatchEvent(new CustomEvent('" + name + "')); })();";
        _webView.EvaluateJavaScriptAsync(jsCode);
    }

    public override void CustomEvent(string name, object detail)
    {
        string jsCode = "(function() { window.dispatchEvent(new CustomEvent('" + name + "', { detail: " + JsonSerializer.Serialize(detail) + "})); })();";
        _webView.EvaluateJavaScriptAsync(jsCode);
    }
}