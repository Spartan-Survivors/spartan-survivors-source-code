using BathrobeCore.TextureAtlases;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BathrobeCore.Sprites
{
    public interface ISpriteBatchDrawable
    {
        bool IsVisible { get; }
        TextureRegion2D TextureRegion { get; }
        Vector2 Position { get; }
        float Rotation { get; }
        Vector2 Scale { get; }
        Color Color { get; }
        Vector2 Origin { get; }
        SpriteEffects Effect { get; }
    }
}
