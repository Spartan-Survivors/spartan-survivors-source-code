using SpartanSurvivors.Shared.Structs;
using System;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace SpartanSurvivors.Tool.Models
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class RankLevel : ICloneable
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

        public RankLevel Clone()
        {
            return (RankLevel)MemberwiseClone();
        }

        object ICloneable.Clone()
        {
            return Clone();
        }
    }

    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class Rank : CustomViewModel
    {
        [DataMember(Name = "DivideValue", Order = 0)]
        private int _divideValue = 1;
        public int DivideValue
        {
            get => _divideValue;
            set
            {
                SetPropertyValue(ref _divideValue, value, nameof(DivideValue));
            }
        }

        [DataMember(Order = 1)]
        public ObservableCollection<RankLevel> Levels { get; set; }

        [DataMember(Name = "CalculationType", Order = 2)]
        private int _calculationType = (int)CalculationTypeEnum.ByKills;
        public int CalculationType
        {
            get => _calculationType;
            set
            {
                SetPropertyValue(ref _calculationType, value, nameof(CalculationType));
            }
        }

        public Rank()
        {
            if (Levels == null)
            {
                Levels = [new RankLevel { Name = "The Rookie" }];
            }
        }
    }
}
