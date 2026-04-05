using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class XPOrbRange
    {
        [DataMember(Order = 0)]
        public int Range { get; set; }

        [DataMember(Order = 1)]
        public string Sprite { get; set; }

        public XPOrbRange()
        {
            Range = 0;
            Sprite = string.Empty;
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class XPOrb
    {
        [DataMember(Order = 0)]
        public float HitboxX { get; set; } = 0;

        [DataMember(Order = 1)]
        public float HitboxY { get; set; } = 0;

        [DataMember(Order = 2)]
        public float MergedHitboxX { get; set; } = 0;

        [DataMember(Order = 3)]
        public float MergedHitboxY { get; set; } = 0;

        [DataMember(Order = 4)]
        public List<XPOrbRange> XPRange { get; set; } = new List<XPOrbRange>();
    }
}
