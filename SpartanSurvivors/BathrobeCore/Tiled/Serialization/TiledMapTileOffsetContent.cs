using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    [XmlRoot(ElementName = "tileoffset")]
    public class TiledMapTileOffsetContent
    {
        [XmlAttribute(AttributeName = "x")] public int X;

        [XmlAttribute(AttributeName = "y")] public int Y;

        public override string ToString()
        {
            return $"{X}, {Y}";
        }
    }
}