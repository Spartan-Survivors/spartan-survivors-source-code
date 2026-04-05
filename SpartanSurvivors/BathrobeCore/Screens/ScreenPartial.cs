using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace BathrobeCore.Screens
{
    public abstract class ScreenPartial
    {
        protected bool _isOpen = false;

        public virtual void LoadContent(ContentManager Content, GraphicsDevice GraphicsDevice) { }
        public virtual void Open() { _isOpen = true; }
        public virtual void Close() { _isOpen = false; }
        public abstract void Update(GameTime gameTime);
        public abstract void Draw(GameTime gameTime);

        public bool IsOpen()
        {
            return _isOpen;
        }
    }
}
