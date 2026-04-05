using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public struct TiledMapTileContent
    {
        [XmlAttribute(AttributeName = "gid")] public uint GlobalIdentifier;
    }
}