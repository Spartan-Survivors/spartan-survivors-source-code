using Microsoft.Xna.Framework.Content.Pipeline;

namespace BathrobeCore.Content.Pipeline
{
    public class ContentLogger
    {
        public static ContentBuildLogger Logger { get; set; }

        public static void Log(string message)
        {
            Logger?.LogMessage(message);
        }
    }
}