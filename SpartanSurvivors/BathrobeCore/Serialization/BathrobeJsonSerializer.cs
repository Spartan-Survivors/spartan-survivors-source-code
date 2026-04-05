using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;


namespace BathrobeCore.Serialization
{
    public class BathrobeJsonSerializer : JsonSerializer
    {
        public BathrobeJsonSerializer(ContentManager contentManager, GraphicsDevice graphicsDevice, string contentPath, NullValueHandling nullValueHandling = NullValueHandling.Include)
        {
            Converters.Add(new BathrobeTextureAtlasJsonConverter(contentManager, graphicsDevice, contentPath));
            Converters.Add(new Size2JsonConverter());

            Converters.Add(new ColorJsonConverter());
            Converters.Add(new HslColorJsonConverter());
            Converters.Add(new RangeJsonConverter<int>());
            Converters.Add(new RangeJsonConverter<float>());
            Converters.Add(new RangeJsonConverter<HslColor>());
            Converters.Add(new ThicknessJsonConverter());
            Converters.Add(new RectangleFJsonConverter());
            Converters.Add(new Size2JsonConverter());

            ContractResolver = new ShortNameJsonContractResolver();
            NullValueHandling = nullValueHandling;
            Formatting = Formatting.Indented;
        }
    }
}
