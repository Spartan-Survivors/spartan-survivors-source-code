using BathrobeCore;
using BathrobeCore.BitmapFonts;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class DecalRenderer : EntityDrawSystem
    {
        private readonly SpriteBatch _spriteBatch;
        private OrthographicCamera _camera;
        private RefBool _isPaused;

        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<AnimatedSprite> _animatedSpriteMapper;
        private ComponentMapper<Sprite> _spriteMapper;

        public DecalRenderer(SpriteBatch spriteBatch, RefBool isPaused, OrthographicCamera camera, ContentManager manager, GraphicsDevice GraphicsDevice)
         : base(Aspect.All(typeof(Transform2))
               .One(typeof(DecalComponent)))
        {
            _spriteBatch = spriteBatch;
            _camera = camera;
            _isPaused = isPaused;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _animatedSpriteMapper = mapperService.GetMapper<AnimatedSprite>();
            _spriteMapper = mapperService.GetMapper<Sprite>();
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp,
                    transformMatrix: _camera.GetViewMatrix());

            foreach (var entity in ActiveEntities)
            {
                if (_transformMapper.TryGet(entity, out var transform))
                {
                    if (_animatedSpriteMapper.TryGet(entity, out var animatedSprite))
                    {
                        if (!_isPaused.Value)
                            animatedSprite.Update(gameTime.GetElapsedSeconds());
                        _spriteBatch.Draw(animatedSprite, transform, true);
                    }
                    else if (_spriteMapper.TryGet(entity, out var sprite))
                        _spriteBatch.Draw(sprite, transform, true);
                }
            }

            _spriteBatch.End();
        }
    }
}
