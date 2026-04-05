using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared
{
    public enum InputType
    {
        MouseAndKeyboard,
        Gamepad,
        Touch,
    }

    public static class Global
    {
        public static bool IsActive = true;

        public static bool IsXbox = false;

        public static Perk GlobalStatisticsBonus = new Perk();

        public static int GlobalEndlessPowerCyclePercentage = 0;

        public static bool IsLowRamDevice = false;

        public static Vector2 ScreenSize = Vector2.Zero;

        public static InputType InputType;

#if TOOLKIT || TOOLKIT_GAME
        public static bool RenderInMobile = false;
#endif
    }
}
