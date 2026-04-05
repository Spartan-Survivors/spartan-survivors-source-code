using BathrobeCore.Content;
using Microsoft.Xna.Framework.Content;
using Newtonsoft.Json;

namespace BathrobeCore.Serialization
{
    public class JsonContentLoader : IContentLoader
    {
        public T Load<T>(ContentManager contentManager, string path)
        {
            using (var stream = contentManager.OpenStream(path))
            using (var reader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(reader))
            {
                var serializer = new MonoGameJsonSerializer(contentManager, path);
                return serializer.Deserialize<T>(jsonReader);
            }
        }
    }
}
