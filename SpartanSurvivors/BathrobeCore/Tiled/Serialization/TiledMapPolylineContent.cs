using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public class TiledMapPolylineContent
    {
        [XmlAttribute(AttributeName = "points")]
        public string Points { get; set; }
    }
}