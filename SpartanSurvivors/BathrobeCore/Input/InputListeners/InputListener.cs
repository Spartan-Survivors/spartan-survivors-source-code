using Microsoft.Xna.Framework;

namespace BathrobeCore.Input.InputListeners
{
    public abstract class InputListener
    {
        protected InputListener()
        {
        }

        public abstract void Update(GameTime gameTime);
    }
}