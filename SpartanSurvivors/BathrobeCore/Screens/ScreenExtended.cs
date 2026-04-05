using Microsoft.Xna.Framework;

namespace BathrobeCore.Screens
{
    public abstract class ScreenExtended : IDisposable
    {
        public ScreenManagerExtended ScreenManager { get; internal set; }

        public virtual void Dispose() { }
        public virtual void Initialize() { }
        public virtual void LoadContent() { }
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public virtual async Task LoadContentAsync() { }
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        public virtual void UnloadContent() { }
        public abstract void Update(GameTime gameTime);
        public abstract void Draw(GameTime gameTime);
    }
}
