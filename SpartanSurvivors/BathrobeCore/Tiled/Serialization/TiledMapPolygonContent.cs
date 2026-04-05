using System.Xml.Serialization;

namespace BathrobeCore.Tiled.Serialization
{
    public class TiledMapPolygonContent
    {
        [XmlAttribute(AttributeName = "points")]
        public string Points { get; set; }
    }
}