using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace BathrobeCore.Input
{
    public static class GamePadExtended
    {
        private static GamePadState _currentGamePadState;

        private static GamePadState _previousGamePadState;

        public static GamePadStateExtended GetState()
        {
            return new GamePadStateExtended(_currentGamePadState, _previousGamePadState);
        }

        public static void Update()
        {
            _previousGamePadState = _currentGamePadState;
            _currentGamePadState = GamePad.GetState(PlayerIndex.One);
        }
    }
}