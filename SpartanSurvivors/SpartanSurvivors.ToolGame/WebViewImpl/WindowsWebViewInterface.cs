using SpartanSurvivors.Shared;

namespace SpartanSurvivors.ToolGame.WebViewImpl
{
    public class WindowsWebViewInterface
    {
        private SSWebView _webView;

        public WindowsWebViewInterface(SSWebView webView)
        {
            _webView = webView;
        }

        public void loadScene(string sceneName)
        {
            _webView.LoadScene(sceneName, null);
        }

        public void loadSceneWithParam(string sceneName, string param)
        {
            _webView.LoadScene(sceneName, param);
        }

        public void closeGame()
        {
            _webView.CloseGame();
        }

        public void playSound(string soundName)
        {
            _webView.PlaySound(soundName);
        }

        public void pause()
        {
            _webView.Pause();
        }

        public void resume()
        {
            _webView.Resume();
        }

        public void exit()
        {
            _webView.Exit();
        }

        public void movePlayer(float dirX, float dirY, float speed)
        {
            if (_webView.MovePlayer != null)
                _webView.MovePlayer(dirX, dirY, speed);
        }

        public string getLevels()
        {
            return _webView.GetLevels != null ? _webView.GetLevels() : null;
        }

        public string getDifficulties()
        {
            return _webView.GetDifficulties != null ? _webView.GetDifficulties() : null;
        }

        public string getPlayers()
        {
            return _webView.GetPlayers != null ? _webView.GetPlayers() : null;
        }

        public void setDifficulty(string id)
        {
            _webView.SetDifficulty(id);
        }

        public void setPlayer(string id)
        {
            _webView.SetPlayer(id);
        }

        public string getPlayerData()
        {
            return _webView.GetPlayerData != null ? _webView.GetPlayerData() : null;
        }

        public string getRanks()
        {
            return _webView.GetRanks != null ? _webView.GetRanks() : null;
        }

        public string getUpgrades()
        {
            return _webView.GetUpgrades != null ? _webView.GetUpgrades() : null;
        }

        public int unlockUpgrade(string id)
        {
            return _webView.UnlockUpgrade != null ? _webView.UnlockUpgrade(id) : -1;
        }

        public int resetUpgrades()
        {
            return _webView.ResetUpgrades();
        }

        public string getSettings()
        {
            return _webView.GetSettings != null ? _webView.GetSettings() : null;
        }

        public string getCustomGame()
        {
            return _webView.GetCustomGame != null ? _webView.GetCustomGame() : null;
        }

        public void saveCustomGame(bool a, int b, int c, int d, int e, bool f, bool g, int h)
        {
            _webView.SaveCustomGame(a, b, c, d, e, f, g, h);
        }

        public void saveVolumeSettings(int volume)
        {
            _webView.SaveVolumeSettings(volume);
        }

        public void saveSoundVolumeSettings(int volume)
        {
            _webView.SaveSoundVolumeSettings(volume);
        }

        public void saveMusicVolumeSettings(int volume)
        {
            _webView.SaveMusicVolumeSettings(volume);
        }

        public void saveTimeScaleSettings(float timeScale)
        {
            _webView.SaveTimeScaleSettings(timeScale);
        }

        public void saveKeyboardLayoutSettings(int keyboardLayout)
        {
            _webView.SaveKeyboardLayoutSettings(keyboardLayout);
        }

        public void saveFullscreenSettings(bool fullscreen)
        {
            _webView.SaveFullscreenSettings(fullscreen);
        }

        public void saveCustomCursorSettings(bool value)
        {
            _webView.SaveCustomCursorSettings(value);
        }

        public void resetSave()
        {
            _webView.ResetSave();
        }

        public void skipLevelUp()
        {
            _webView.SkipLevelUp();
        }

        public void getRewardLevelUp(int id)
        {
            _webView.GetRewardLevelUp(id);
        }

        public void forceUpdateHUD()
        {
            _webView.ForceUpdateHUD();
        }

        public void generateStatisticsCard(string username)
        {
            _webView.GenerateStatisticsCard(username);
        }

        public string getUsername()
        {
            return _webView.GetUsername != null ? _webView.GetUsername() : null;
        }

        public void setCursorVisibility(bool isVisible)
        {
            _webView.SetCursorVisibility?.Invoke(isVisible);
        }
    }
}
