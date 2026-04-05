using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    public enum CalculationTypeEnum : byte
    {
        ByKills = 0,
        ByScore
    };

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class RankLevel
    {
        [DataMember(Order = 0)]
        public string Name { get; set; }

        [DataMember(Order = 3)]
        public string Sprite { get; set; }

        [DataMember(Order = 4)]
        public int Threshold { get; set; }

        // Rewards
        [DataMember(Order = 2)]
        public uint SP { get; set; } = 0;

        [DataMember(Order = 5)]
        public string? WeaponId { get; set; } = null;

        [DataMember(Order = 1)]
        public string? PerkId { get; set; } = null;

        public RankLevel(string name)
        {
            Name = name;
            Sprite = "";
            Threshold = int.MaxValue;
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Rank
    {
        [DataMember(Order = 0)]
        public int DivideValue { get; set; }

        [DataMember(Order = 1)]
        public List<RankLevel> Levels { get; set; }

        [DataMember(Order = 2)]
        public int CalculationType { get; set; } = (int)CalculationTypeEnum.ByKills;
    }
}
