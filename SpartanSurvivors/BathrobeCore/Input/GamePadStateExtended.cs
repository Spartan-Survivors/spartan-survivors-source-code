using Microsoft.Xna.Framework.Input;

namespace BathrobeCore.Input
{
    public struct GamePadStateExtended
    {
        private GamePadState _currentGamePadState;

        private GamePadState _previousGamePadState;

        public GamePadStateExtended(GamePadState currentGamePadState, GamePadState previousGamePadState)
        {
            _currentGamePadState = currentGamePadState;
            _previousGamePadState = previousGamePadState;
        }

        public GamePadDPad DPad()
        {
            return _currentGamePadState.DPad;
        }

        public GamePadThumbSticks ThumbSticks()
        {
            return _currentGamePadState.ThumbSticks;
        }

        public bool IsKeyDown(Buttons key)
        {
            return _currentGamePadState.IsButtonDown(key);
        }

        public bool IsKeyUp(Buttons key)
        {
            return _currentGamePadState.IsButtonUp(key);
        }

        public bool WasKeyReleased(Buttons key)
        {
            if (_previousGamePadState.IsButtonDown(key))
            {
                return _currentGamePadState.IsButtonUp(key);
            }

            return false;
        }

        public bool WasKeyPressed(Buttons key)
        {
            if (_previousGamePadState.IsButtonUp(key))
            {
                return _currentGamePadState.IsButtonDown(key);
            }

            return false;
        }
    }
}
