using BathrobeCore.TextureAtlases;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;

namespace BathrobeCore.Serialization
{
    public class BathrobeTextureAtlasJsonConverter : JsonConverter
    {
        private class InlineTextureAtlas
        {
            public string Texture { get; set; }

            public int RegionWidth { get; set; }

            public int RegionHeight { get; set; }
        }

        private readonly ContentManager _contentManager;

        private readonly GraphicsDevice _graphicsDevice;

        private readonly string _path;

        public BathrobeTextureAtlasJsonConverter(ContentManager contentManager, GraphicsDevice graphicsDevice, string path)
        {
            _contentManager = contentManager;
            _graphicsDevice = graphicsDevice;
            _path = path;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            InlineTextureAtlas inlineTextureAtlas = serializer.Deserialize<InlineTextureAtlas>(reader);
            string fileName = Path.GetFileName(inlineTextureAtlas.Texture);
            string directoryName = Path.GetDirectoryName(_path);
            string fullPath = Path.GetFullPath(Path.Combine(directoryName, fileName));

            Texture2D texture;
            texture = IResourceManager.GetInstance().LoadTexture2D(_contentManager, _graphicsDevice, fullPath, false);

            return TextureAtlas.Create(fullPath, texture, inlineTextureAtlas.RegionWidth, inlineTextureAtlas.RegionHeight);
        }

        private string GetContentPath(string relativePath)
        {
            return Path.Combine(Path.GetDirectoryName(_path), relativePath);
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(TextureAtlas);
        }
    }
}
