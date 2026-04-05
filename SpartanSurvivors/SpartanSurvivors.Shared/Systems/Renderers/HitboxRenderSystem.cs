using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Graphics;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Collision;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Dynamics;
using System;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class HitboxRenderSystem : EntityDrawSystem
    {
        private readonly SpriteBatch _spriteBatch;
        private OrthographicCamera _camera;
        private ComponentMapper<Body> _bodyComponent;
        private RefBool _isRender;
        private IPrimitiveBatch _primitiveBatch;

        public HitboxRenderSystem(SpriteBatch spriteBatch, GraphicsDevice graphics, RefBool isRender, OrthographicCamera camera)
            : base(Aspect.All(typeof(Body)))
        {
            _spriteBatch = spriteBatch;
            _isRender = isRender;
            _camera = camera;
            _primitiveBatch = new PrimitiveBatch(graphics, 1000);
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _bodyComponent = mapperService.GetMapper<Body>();
        }

        private AABB GetAABB(Body body, Fixture fixture)
        {
            Transform trans = body.GetTransform();

            AABB bounds;
            fixture.Shape.ComputeAABB(out bounds, ref trans, 0);
            return bounds;
        }

        private void DrawAABB(ref AABB aabb, Color color)
        {
            Vector2[] verts = new Vector2[4];
            verts[0] = new Vector2(aabb.LowerBound.X * Config.PHYSICS_ENGINE_SCALE, aabb.LowerBound.Y * Config.PHYSICS_ENGINE_SCALE);
            verts[1] = new Vector2(aabb.UpperBound.X * Config.PHYSICS_ENGINE_SCALE, aabb.LowerBound.Y * Config.PHYSICS_ENGINE_SCALE);
            verts[2] = new Vector2(aabb.UpperBound.X * Config.PHYSICS_ENGINE_SCALE, aabb.UpperBound.Y * Config.PHYSICS_ENGINE_SCALE);
            verts[3] = new Vector2(aabb.LowerBound.X * Config.PHYSICS_ENGINE_SCALE, aabb.UpperBound.Y * Config.PHYSICS_ENGINE_SCALE);

            DrawPolygon(verts, 4, color);
        }

        private void DrawPolygon(Vector2[] vertices, int count, Color color, bool closed = true)
        {
            if (!_primitiveBatch.IsReady())
                throw new InvalidOperationException("BeginCustomDraw must be called before drawing anything.");

            for (int i = 0; i < count - 1; i++)
            {
                _primitiveBatch.AddVertex(ref vertices[i], color, PrimitiveType.LineList);
                _primitiveBatch.AddVertex(ref vertices[i + 1], color, PrimitiveType.LineList);
            }
            if (closed)
            {
                _primitiveBatch.AddVertex(ref vertices[count - 1], color, PrimitiveType.LineList);
                _primitiveBatch.AddVertex(ref vertices[0], color, PrimitiveType.LineList);
            }
        }

        public override void Draw(GameTime gameTime)
        {
            if (_isRender.Value)
            {
                var proj = _camera.GetProjectionMatrix();
                var view = _camera.GetViewMatrix();
                var world = _camera.GetInverseViewMatrix();
                _primitiveBatch.Begin(ref proj, ref view, ref world, null, null, null, null, 1.0f);

                foreach (var entity in ActiveEntities)
                {
                    var entityBody = _bodyComponent.Get(entity);
                    foreach (var fixture in entityBody.FixtureList)
                    {
                        var bounds = GetAABB(entityBody, fixture);
                        DrawAABB(ref bounds, new Color(fixture.IsSensor ? Color.Yellow : Color.Red, 0.5f));
                    }
                }

                _primitiveBatch.End();
            }
        }
    }
}
