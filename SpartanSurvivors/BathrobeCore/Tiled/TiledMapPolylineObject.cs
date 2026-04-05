using Microsoft.Xna.Framework;

namespace BathrobeCore.Tiled
{
    public sealed class TiledMapPolylineObject : TiledMapObject
    {
        public TiledMapPolylineObject(int identifier, string name, Vector2[] points, Size2 size, Vector2 position, float rotation = 0, float opacity = 1, bool isVisible = true, string type = null)
            : base(identifier, name, size, position, rotation, opacity, isVisible, type)
        {
            Points = points;
        }

        public Vector2[] Points { get; }
    }
}