using BathrobeCore.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using nkast.Aether.Physics2D.Collision;
using SpartanSurvivors.Shared;
using System;

namespace SpartanSurvivors.Tool.Utilities
{
    public class HitBox
    {
        public float Width { get; set; }
        public float Height { get; set; }
        public Color Color { get; set; }

        public static AABB ConvertRectangleToAABB(Vector2 center, float width, float height)
        {
            return new AABB(center, width * Config.PHYSICS_ENGINE_SCALE, height * Config.PHYSICS_ENGINE_SCALE);
        }

        public static void DrawAABB(PrimitiveBatch primitiveBatch, ref AABB aabb, Color color, float scale = 1)
        {
            Vector2[] verts = new Vector2[4];
            verts[0] = new Vector2(aabb.LowerBound.X, aabb.LowerBound.Y);
            verts[1] = new Vector2(aabb.UpperBound.X, aabb.LowerBound.Y);
            verts[2] = new Vector2(aabb.UpperBound.X, aabb.UpperBound.Y);
            verts[3] = new Vector2(aabb.LowerBound.X, aabb.UpperBound.Y);

            DrawPolygon(primitiveBatch, verts, 4, color);
        }

        public static void DrawPolygon(PrimitiveBatch primitiveBatch, Vector2[] vertices, int count, Color color, bool closed = true)
        {
            if (!primitiveBatch.IsReady())
                throw new InvalidOperationException("BeginCustomDraw must be called before drawing anything.");

            for (int i = 0; i < count - 1; i++)
            {
                primitiveBatch.AddVertex(ref vertices[i], color, PrimitiveType.LineList);
                primitiveBatch.AddVertex(ref vertices[i + 1], color, PrimitiveType.LineList);
            }
            if (closed)
            {
                primitiveBatch.AddVertex(ref vertices[count - 1], color, PrimitiveType.LineList);
                primitiveBatch.AddVertex(ref vertices[0], color, PrimitiveType.LineList);
            }
        }
    }
}
