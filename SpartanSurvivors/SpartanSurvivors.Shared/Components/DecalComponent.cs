namespace SpartanSurvivors.Shared.Components
{
    public class DecalComponent
    {
        public float Duration { get; set; } = 0;

        private float _cooldown { get; set; } = 0;

        public float Ratio { get; private set; }

        public float Cooldown
        {
            get { return _cooldown; }
            set
            {
                _cooldown = value;
                CalculateRatio();
            }
        }

        public bool IsAlive()
        {
            return Cooldown < Duration;
        }

        private void CalculateRatio()
        {
            Ratio = _cooldown / Duration;
        }
    }
}
