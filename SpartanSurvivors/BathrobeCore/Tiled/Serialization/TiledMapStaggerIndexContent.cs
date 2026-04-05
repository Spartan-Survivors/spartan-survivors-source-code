using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public enum TiledMapStaggerIndexContent : byte
    {
        [XmlEnum("even")] Even,
        [XmlEnum("odd")] Odd
    }
}