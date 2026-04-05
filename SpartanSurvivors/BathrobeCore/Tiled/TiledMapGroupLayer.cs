using Microsoft.Xna.Framework;

namespace BathrobeCore.Tiled
{
    public class TiledMapGroupLayer : TiledMapLayer
    {
        public List<TiledMapLayer> Layers { get; }
        public TiledMapGroupLayer(string name, string type, List<TiledMapLayer> layers, Vector2? offset = null, Vector2? parallaxFactor = null, float opacity = 1, bool isVisible = true)
            : base(name, type, offset, parallaxFactor, opacity, isVisible)
        {
            Layers = layers;
        }
    }
}
