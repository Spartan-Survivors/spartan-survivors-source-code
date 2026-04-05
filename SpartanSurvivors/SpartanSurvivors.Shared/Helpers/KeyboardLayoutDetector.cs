using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Input;

namespace SpartanSurvivors.Shared.Helpers
{

    public static class KeyboardLayoutDetector
    {
        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        private const uint MAPVK_VSC_TO_VK = 1;

        // Physical Scan Codes
        private const uint SCAN_CODE_Q = 0x10; // Top-left letter key
        private const uint SCAN_CODE_Y = 0x15; // Key next to T

        public enum KeyboardLayoutType
        {
            Qwerty,
            Azerty,
            Qwertz,
            Unknown
        }

        public static KeyboardLayoutType GetLayout()
        {
            uint mappedKey = MapVirtualKey(SCAN_CODE_Q, MAPVK_VSC_TO_VK);

            Keys key = (Keys)mappedKey;

            if (key == Keys.A) return KeyboardLayoutType.Azerty;
            if (key == Keys.Q)
            {
                // If the first key is Q, it could be QWERTY or QWERTZ. 
                // We check the Y/Z swap to be sure.
                // On US QWERTY, Scan Code 0x15 is 'Y'. 
                // On QWERTZ, Scan Code 0x15 is 'Z'.
                uint mappedY = MapVirtualKey(SCAN_CODE_Y, MAPVK_VSC_TO_VK);
                if ((Keys)mappedY == Keys.Z) return KeyboardLayoutType.Qwertz;

                return KeyboardLayoutType.Qwerty;
            }

            return KeyboardLayoutType.Unknown;
        }
    }

}