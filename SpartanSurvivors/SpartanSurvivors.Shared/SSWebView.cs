using BathrobeCore.UI;
using System;
using System.Diagnostics.Metrics;

namespace SpartanSurvivors.Shared
{
    public class SSWebView : WebView
    {
        protected bool _isLoaded = false;

        public bool IsLoaded()
        {
            return _isLoaded;
        }

        public void SendFPS(int fps)
        {
            var obj = new { fps };
            CustomEvent("fps", obj);
        }

        public void SendXP(float xp)
        {
            var obj = new { xp };
            CustomEvent("xp", obj);
        }

        public void SendLevel(int level)
        {
            var obj = new { level };
            CustomEvent("level", obj);
        }

        public void SendMelee(int melee)
        {
            var obj = new { melee };
            CustomEvent("melee", obj);
        }

        public void SendShield(float shield)
        {
            var obj = new { shield };
            CustomEvent("shield", obj);
        }

        public void SendOvershield(float shield)
        {
            var obj = new { shield };
            CustomEvent("overshield", obj);
        }

        public void SendHealth(float health)
        {
            var obj = new { health };
            CustomEvent("health", obj);
        }

        public void SendTimer(string timer)
        {
            var obj = new { timer };
            CustomEvent("timer", obj);
        }

        public void SendScore(ulong score)
        {
            var obj = new { score };
            CustomEvent("score", obj);
        }

        public void SendPause()
        {
            CustomEvent("pause");
            Focus();
        }

        public void SendResume()
        {
            CustomEvent("resume");
        }

        public void SendExit()
        {
            CustomEvent("exit");
        }

        public void SendLevelUp(object rewards)
        {
            var obj = new { rewards };
            CustomEvent("levelup", obj);
            Focus();
        }

        public void SendLoadout(object loadout)
        {
            var obj = new { loadout };
            CustomEvent("loadout", obj);
        }

        public void SendGameOver(object data)
        {
            var obj = new { data };
            CustomEvent("gameover", obj);
            Focus();
        }

        public void SendVictory(object data)
        {
            var obj = new { data };
            CustomEvent("victory", obj);
            Focus();
        }

        public void SendDropAngle(string id, float angle)
        {
            var obj = new { id, angle };
            CustomEvent("dropAngle", obj);
        }

        public void SendDropDelete(string id)
        {
            var obj = new { id };
            CustomEvent("dropDelete", obj);
        }

        public void SendBossHealth(string id, float x, float y, int virtualWidth, int virtualHeight, float offset, float health)
        {
            var obj = new { id, x, y, virtualWidth, virtualHeight, offset, health };
            CustomEvent("bossHealth", obj);
        }

        public void SendOverlayEffect(string effectName, float r, float g, float b, float a, float duration)
        {
            var obj = new { effectName, r, g, b, a, duration };
            CustomEvent("overlayEffect", obj);
        }

        public void SendStopOverlayEffect(string effectName)
        {
            var obj = new { effectName };
            CustomEvent("stopOverlayEffect", obj);
        }

        public void SendPlayerScreenPosition(float x, float y, int virtualWidth, int virtualHeight)
        {
            var obj = new { x, y, virtualWidth, virtualHeight };
            CustomEvent("playerScreenPosition", obj);
        }

        public void SendPlayerOrientation(float rotation)
        {
            var obj = new { rotation };
            CustomEvent("playerOrientation", obj);
        }

        // Actions
        public Action? CloseGame = null;
        public Action<string, string>? LoadScene = null;
        public Action<string>? PlaySound = null;
        public Action? Pause = null;
        public Action? Resume = null;
        public Action? Exit = null;
        public Action<float, float, float>? MovePlayer = null;
        public Func<string>? GetLevels = null;
        public Func<string>? GetDifficulties = null;
        public Func<string>? GetPlayers = null;
        public Action<string>? SetDifficulty = null;
        public Action<string>? SetPlayer = null;
        public Func<string>? GetPlayerData = null;
        public Func<string>? GetRanks = null;
        public Func<string>? GetUpgrades = null;
        public Func<int>? ResetUpgrades = null;
        public Func<string, int>? UnlockUpgrade = null;
        public Func<string>? GetSettings = null;
        public Func<string>? GetCustomGame = null;
        public Action<bool, int, int, int, int, bool, bool, int>? SaveCustomGame = null;
        public Action? ResetSave = null;
        public Action<int>? SaveVolumeSettings = null;
        public Action<int>? SaveSoundVolumeSettings = null;
        public Action<int>? SaveMusicVolumeSettings = null;
        public Action<float>? SaveTimeScaleSettings = null;
        public Action<int>? SaveKeyboardLayoutSettings = null;
        public Action<bool>? SaveFullscreenSettings = null;
        public Action<bool>? SaveCustomCursorSettings = null;
        public Action? SkipLevelUp = null;
        public Action<int>? GetRewardLevelUp = null;
        public Action? ForceUpdateHUD = null;
        public Action<string>? GenerateStatisticsCard = null;
        public Func<string>? GetUsername = null;
        public Action<bool> SetCursorVisibility { get; set; }
    }
}
