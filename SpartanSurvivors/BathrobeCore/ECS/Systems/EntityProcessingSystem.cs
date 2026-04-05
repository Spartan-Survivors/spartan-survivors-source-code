using Microsoft.Xna.Framework;

namespace BathrobeCore.ECS.Systems
{
    public abstract class EntityProcessingSystem : EntityUpdateSystem
    {
        protected EntityProcessingSystem(AspectBuilder aspectBuilder)
            : base(aspectBuilder)
        {
        }

        public override void Update(GameTime gameTime)
        {
            Begin(gameTime);

            foreach (var entityId in ActiveEntities)
                Process(gameTime, entityId);

            End();
        }

        public virtual void Begin(GameTime gameTime) { }
        public abstract void Process(GameTime gameTime, int entityId);
        public virtual void End() { }
    }
}