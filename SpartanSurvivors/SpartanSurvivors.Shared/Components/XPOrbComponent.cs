using SpartanSurvivors.Shared.Components.XPOrbData;

namespace SpartanSurvivors.Shared.Components.XPOrbData
{
    public enum State : sbyte
    {
        Default,
        Death,
        Dead,
    }
}

namespace SpartanSurvivors.Shared.Components
{
    public class XPOrbComponent
    {
        public float XP { get; set; } = 5;

        public State State { get; set; } = State.Default;

        public bool IsBig { get; set; } = false;
    }
}
