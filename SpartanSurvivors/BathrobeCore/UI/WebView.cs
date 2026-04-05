using Microsoft.Xna.Framework;

namespace BathrobeCore.UI
{
    public class WebView
    {
        public static string WEBVIEW_FOLDER_PATH = "UI/";

        public virtual void Update(Game game) { }
        public virtual void Resize(uint width, uint height) { }

        public virtual bool Load(string path) { return false; }
        public virtual void Focus() { }
        public virtual void CustomEvent(string name) { }
        public virtual void CustomEvent(string name, object detail) { }

        // Senders
        public void SendInit(bool isCustomCursorEnabled, string customCursor, bool customGame, bool isDesktop, int inputType, int currentLevel, int levelCount)
        {
            var obj = new { isCustomCursorEnabled, customCursor, customGame, isDesktop, inputType, currentLevel, levelCount };
            CustomEvent("init", obj);
        }

        public void SendGoTo(string url)
        {
            var obj = new { targetRoute = url };
            CustomEvent("goTo", obj);
        }
    }
}
