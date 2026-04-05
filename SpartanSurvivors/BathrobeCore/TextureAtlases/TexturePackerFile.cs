using Newtonsoft.Json;

namespace BathrobeCore.TextureAtlases
{
    public class TexturePackerFile
    {
        [JsonProperty("frames")]
        public List<TexturePackerRegion> Regions { get; set; }

        [JsonProperty("meta")]
        public TexturePackerMeta Metadata { get; set; }
    }
}
