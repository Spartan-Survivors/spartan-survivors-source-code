using Microsoft.Xna.Framework;

namespace BathrobeCore.ECS.Systems
{
    public abstract class EntityDrawSystem : EntitySystem, IDrawSystem
    {
        protected EntityDrawSystem(AspectBuilder aspect)
            : base(aspect)
        {
        }

        public abstract void Draw(GameTime gameTime);
    }
}