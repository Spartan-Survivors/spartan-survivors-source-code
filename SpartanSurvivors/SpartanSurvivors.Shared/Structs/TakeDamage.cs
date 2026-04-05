using System.Runtime.Serialization;

namespace SpartanSurvivors.Shared.Structs
{
    [DataContract(Namespace = "http://schemas.datacontract.org/2004/07/SpartanSurvivors.Structs")]
    public class TakeDamage
    {
        [DataMember(Name = "TakeDamageDuration", Order = 7)]
        public float TakeDamageDuration = 200f;

        [DataMember(Name = "TakeDamageDeathDuration", Order = 6)]
        public float TakeDamageDeathDuration = 200f;

        // With Shield
        [DataMember(Name = "TakeDamageColorShieldR", Order = 5)]
        public int TakeDamageColorShieldR { get; set; } = 255;

        [DataMember(Name = "TakeDamageColorShieldG", Order = 4)]
        public int TakeDamageColorShieldG { get; set; } = 0;

        [DataMember(Name = "TakeDamageColorShieldB", Order = 3)]
        public int TakeDamageColorShieldB { get; set; } = 0;

        // Default
        [DataMember(Name = "TakeDamageColorR", Order = 2)]
        public int TakeDamageColorR { get; set; } = 255;

        [DataMember(Name = "TakeDamageColorG", Order = 1)]
        public int TakeDamageColorG { get; set; } = 0;

        [DataMember(Name = "TakeDamageColorB", Order = 0)]
        public int TakeDamageColorB { get; set; } = 0;
    }
}
