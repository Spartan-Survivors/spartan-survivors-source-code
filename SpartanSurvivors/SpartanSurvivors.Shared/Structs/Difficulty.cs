using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Difficulty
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
    }
}
