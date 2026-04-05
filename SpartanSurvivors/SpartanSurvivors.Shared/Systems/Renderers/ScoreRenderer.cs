using BathrobeCore;
using BathrobeCore.BitmapFonts;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class ScoreRenderer : EntityDrawSystem
    {
        private readonly SpriteBatch _spriteBatch;
        private OrthographicCamera _camera;
        private BitmapFont _bitmapFont;

        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<ScoreComponent> _scoreMapper;

        public ScoreRenderer(SpriteBatch spriteBatch, OrthographicCamera camera, ContentManager manager, GraphicsDevice GraphicsDevice, BitmapFont bitmapFont)
         : base(Aspect.All(typeof(Transform2))
               .One(typeof(ScoreComponent)))
        {
            _spriteBatch = spriteBatch;
            _camera = camera;

            _bitmapFont = bitmapFont;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _scoreMapper = mapperService.GetMapper<ScoreComponent>();
        }

        public override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp,
                    transformMatrix: _camera.GetViewMatrix());

            foreach (var entity in ActiveEntities)
            {
                if (_scoreMapper.TryGet(entity, out var score))
                {
                    if (_transformMapper.TryGet(entity, out var transform))
                    {
                        var strRect = _bitmapFont.GetStringRectangle(score.Text);
                        _spriteBatch.DrawString(_bitmapFont, score.Text,
                            new Vector2(transform.Position.X - (strRect.Width * ResourceManager.SCORE_SCALE / 2), transform.Position.Y - (strRect.Height * ResourceManager.SCORE_SCALE / 2) - score.YOffset),
                            new Color(ResourceManager.SCORE_COLOR_R, ResourceManager.SCORE_COLOR_G, ResourceManager.SCORE_COLOR_B, score.Alpha), 0.0f, Vector2.Zero, ResourceManager.SCORE_SCALE);
                    }
                }
            }

            _spriteBatch.End();
        }
    }
}
