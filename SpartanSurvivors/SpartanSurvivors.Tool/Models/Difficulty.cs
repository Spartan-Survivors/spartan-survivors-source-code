using System;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Difficulty : CustomViewModel, ICloneable, IStringId
    {
        [DataMember(Order = 0)]
        public string StringId { get; set; }

        [DataMember(Order = 1)]
        public string Name { get; set; }

        [DataMember(Order = 2)]
        public string Description { get; set; }

        [DataMember(Order = 3)]
        public string Sprite { get; set; }

        [DataMember(Order = 4)]
        public string Perk { get; set; }

        public Difficulty()
        {
            StringId = Guid.NewGuid().ToString();
        }

        public Difficulty Clone()
        {
            var clone = (Difficulty)MemberwiseClone();
            return clone;
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }
}
