using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public enum TiledMapObjectDrawOrderContent : byte
    {
        [XmlEnum(Name = "topdown")] TopDown,
        [XmlEnum(Name = "index")] Manual
    }
}