using BathrobeCore;
using BathrobeCore.ECS;
using Microsoft.Xna.Framework.Graphics;

namespace SpartanSurvivors.Shared.Components
{
    public class CameraComponent
    {
        public OrthographicCamera Camera { get; set; }

        public Entity EntityToFollow { get; set; } = null;

        public bool IsActive { get; set; } = true;

        public CameraComponent(GraphicsDevice graphicsDevice, Entity entityToFollow = null)
        {
            Camera = new OrthographicCamera(graphicsDevice);
            if (entityToFollow != null)
            {
                EntityToFollow = entityToFollow;
            }
        }
    }
}
