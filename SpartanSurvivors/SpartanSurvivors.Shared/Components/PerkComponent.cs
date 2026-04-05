using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Components
{
    public class PerkComponent
    {
        public bool Enabled { get; set; } = true;

        public Perk Data { get; set; }
    }
}
