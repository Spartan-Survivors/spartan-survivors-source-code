using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BathrobeCore.Sprites
{
    public static class SpriteExtensions
    {
        public static void Draw(this Sprite sprite, SpriteBatch spriteBatch, Vector2 position, float rotation, Vector2 scale)
        {
            Draw(spriteBatch, sprite, position, rotation, scale);
        }

        public static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Transform2 transform, bool ignoreDepth = false)
        {
            Draw(spriteBatch, sprite, transform.Position, transform.Rotation, transform.Scale, ignoreDepth);
        }

        public static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Transform2 transform, Color overrideColor, bool ignoreDepth = false)
        {
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));

            if (sprite.IsVisible)
            {
                var texture = sprite.TextureRegion.Texture;
                var sourceRectangle = sprite.TextureRegion.Bounds;

                spriteBatch.Draw(texture, transform.Position, sourceRectangle, overrideColor * sprite.Alpha, transform.Rotation, sprite.Origin, transform.Scale, sprite.Effect, ignoreDepth ? 0.0f : sprite.Depth);
            }
        }

        public static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Vector2 position, float rotation = 0, bool ignoreDepth = false)
        {
            Draw(spriteBatch, sprite, position, rotation, Vector2.One, ignoreDepth);
        }

        public static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Vector2 position, float rotation, Vector2 scale, bool ignoreDepth = false)
        {
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));

            if (sprite.IsVisible)
            {
                var texture = sprite.TextureRegion.Texture;
                var sourceRectangle = sprite.TextureRegion.Bounds;

                spriteBatch.Draw(texture, position, sourceRectangle, sprite.Color * sprite.Alpha, rotation, sprite.Origin, scale, sprite.Effect, ignoreDepth ? 0.0f : sprite.Depth);
            }
        }
    }
}
