using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class RenderRainfall : EntityDrawSystem
    {
        private readonly GraphicsDevice _graphicsDevice;
        private readonly SpriteBatch _spriteBatch;

        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<Raindrop> _raindropMapper;

        public RenderRainfall(GraphicsDevice graphicsDevice)
            : base(Aspect.All(typeof(Transform2), typeof(Raindrop)))
        {
            _graphicsDevice = graphicsDevice;
            _spriteBatch = new SpriteBatch(graphicsDevice);
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _raindropMapper = mapperService.GetMapper<Raindrop>();
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            foreach (var entity in ActiveEntities)
            {
                var transform = _transformMapper.Get(entity);
                var raindrop = _raindropMapper.Get(entity);

                _spriteBatch.FillRectangle(transform.Position, raindrop.Size, raindrop.Color);
            }

            _spriteBatch.End();
        }
    }
}
