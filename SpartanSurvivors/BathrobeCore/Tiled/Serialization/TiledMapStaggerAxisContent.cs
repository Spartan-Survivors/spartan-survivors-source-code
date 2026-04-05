using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public enum TiledMapStaggerAxisContent : byte
    {
        [XmlEnum("x")] X,
        [XmlEnum("y")] Y
    }
}