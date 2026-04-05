using Android.Content;
using Android.Webkit;
using Java.Interop;
using SpartanSurvivors.Shared;
using System;

namespace SpartanSurvivors.Android.WebViewImpl
{
    public class AndroidWebViewInterface : Java.Lang.Object
    {
        private readonly Context _context;
        private SSWebView _webView;

        public AndroidWebViewInterface(Context c, SSWebView webView)
        {
            _context = c;
            _webView = webView;
        }

        [JavascriptInterface]
        [Export("loadScene")]
        public void LoadScene(string sceneName)
        {
            _webView.LoadScene(sceneName, null);
        }

        [JavascriptInterface]
        [Export("loadScene")]
        public void LoadScene(string sceneName, string param)
        {
            _webView.LoadScene(sceneName, param);
        }

        [JavascriptInterface]
        [Export("playSound")]
        public void PlaySound(string soundName)
        {
            _webView.PlaySound(soundName);
        }

        [JavascriptInterface]
        [Export("pause")]
        public void Pause()
        {
            _webView.Pause();
        }

        [JavascriptInterface]
        [Export("resume")]
        public void Resume()
        {
            _webView.Resume();
        }

        [JavascriptInterface]
        [Export("exit")]
        public void Exit()
        {
            _webView.Exit();
        }

        [JavascriptInterface]
        [Export("movePlayer")]
        public void MovePlayer(float dirX, float dirY, float speed)
        {
            if (_webView.MovePlayer != null)
                _webView.MovePlayer(dirX, dirY, speed);
        }

        [JavascriptInterface]
        [Export("getLevels")]
        public string GetLevels()
        {
            return _webView.GetLevels != null ? _webView.GetLevels() : null;
        }
        
        [JavascriptInterface]
        [Export("getDifficulties")]
        public string GetDifficulties()
        {
            return _webView.GetDifficulties != null ? _webView.GetDifficulties() : null;
        }

        [JavascriptInterface]
        [Export("getPlayers")]
        public string GetPlayers()
        {
            return _webView.GetPlayers != null ? _webView.GetPlayers() : null;
        }

        [JavascriptInterface]
        [Export("setDifficulty")]
        public void SetDifficulty(string id)
        {
            _webView.SetDifficulty(id);
        }

        [JavascriptInterface]
        [Export("setPlayer")]
        public void SetPlayer(string id)
        {
            _webView.SetPlayer(id);
        }

        [JavascriptInterface]
        [Export("getPlayerData")]
        public string GetPlayerData()
        {
            return _webView.GetPlayerData != null ? _webView.GetPlayerData() : null;
        }

        [JavascriptInterface]
        [Export("getRanks")]
        public string GetRanks()
        {
            return _webView.GetRanks != null ? _webView.GetRanks() : null;
        }

        [JavascriptInterface]
        [Export("getUpgrades")]
        public string GetUpgrades()
        {
            return _webView.GetUpgrades != null ? _webView.GetUpgrades() : null;
        }

        [JavascriptInterface]
        [Export("unlockUpgrade")]
        public int UnlockUpgrade(string id)
        {
            return _webView.UnlockUpgrade != null ? _webView.UnlockUpgrade(id) : -1;
        }

        [JavascriptInterface]
        [Export("resetUpgrades")]
        public int ResetUpgrades()
        {
            return _webView.ResetUpgrades();
        }

        [JavascriptInterface]
        [Export("getSettings")]
        public string GetSettings()
        {
            return _webView.GetSettings != null ? _webView.GetSettings() : null;
        }

        [JavascriptInterface]
        [Export("getCustomGame")]
        public string GetCustomGame()
        {
            return _webView.GetCustomGame != null ? _webView.GetCustomGame() : null;
        }

        [JavascriptInterface]
        [Export("saveCustomGame")]
        public void SaveCustomGame(bool a, int b, int c, int d, int e, bool f, bool g, int h)
        {
            _webView.SaveCustomGame(a, b, c, d, e, f, g, h);
        }

        [JavascriptInterface]
        [Export("saveVolumeSettings")]
        public void SaveVolumeSettings(int volume)
        {
            _webView.SaveVolumeSettings(volume);
        }

        [JavascriptInterface]
        [Export("saveSoundVolumeSettings")]
        public void SaveSoundVolumeSettings(int volume)
        {
            _webView.SaveSoundVolumeSettings(volume);
        }

        [JavascriptInterface]
        [Export("saveMusicVolumeSettings")]
        public void SaveMusicVolumeSettings(int volume)
        {
            _webView.SaveMusicVolumeSettings(volume);
        }
        
        [JavascriptInterface]
        [Export("saveTimeScaleSettings")]
        public void SaveTimeScaleSettings(float timeScale)
        {
            _webView.SaveTimeScaleSettings(timeScale);
        }

        [JavascriptInterface]
        [Export("saveKeyboardLayoutSettings")]
        public void SaveKeyboardLayoutSettings(int keyboard)
        {
            _webView.SaveKeyboardLayoutSettings(keyboard);
        }

        [JavascriptInterface]
        [Export("saveFullscreenSettings")]
        public void SaveFullscreenSettings(bool fullscreen)
        {
            _webView.SaveFullscreenSettings(fullscreen);
        }

        [JavascriptInterface]
        [Export("saveCustomCursorSettings")]
        public void SaveCustomCursorSettings(bool value)
        {
            _webView.SaveCustomCursorSettings(value);
        }

        [JavascriptInterface]
        [Export("resetSave")]
        public void ResetSave()
        {
            _webView.ResetSave();
        }

        [JavascriptInterface]
        [Export("skipLevelUp")]
        public void SkipLevelUp()
        {
            _webView.SkipLevelUp();
        }

        [JavascriptInterface]
        [Export("getRewardLevelUp")]
        public void GetRewardLevelUp(int id)
        {
            _webView.GetRewardLevelUp(id);
        }

        [JavascriptInterface]
        [Export("forceUpdateHUD")]
        public void ForceUpdateHUD()
        {
            _webView.ForceUpdateHUD();
        }

        [JavascriptInterface]
        [Export("getUsername")]
        public string GetUsername()
        {
            return _webView.GetUsername != null ? _webView.GetUsername() : null;
        }
    }
}
