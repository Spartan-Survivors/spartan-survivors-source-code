using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;

namespace BathrobeCore.Serialization
{
    public class JsonLoader
    {
        public T Load<T>(ContentManager contentManager, GraphicsDevice graphicsDevice, string path)
        {
            using StreamReader reader = new StreamReader(path);
            using JsonTextReader reader2 = new JsonTextReader(reader);
            return new BathrobeJsonSerializer(contentManager, graphicsDevice, path).Deserialize<T>(reader2);
        }
    }
}
