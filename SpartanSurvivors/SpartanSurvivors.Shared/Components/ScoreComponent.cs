namespace SpartanSurvivors.Shared.Components
{
    public class ScoreComponent : DecalComponent
    {
        public string Text { get; set; }

        public float Alpha { get; set; } = 1.0f;

        public ScoreComponent() : base() { }

        // YOffset
        public float YOffset { get; set; } = 0.0f;

        public float YOffsetRatio { get; private set; }

        private float _yOffsetCooldown { get; set; } = 0;

        public float YOffsetCooldown
        {
            get { return _yOffsetCooldown; }
            set
            {
                _yOffsetCooldown = value;
                CalculateYOffsetRatio();
            }
        }

        private void CalculateYOffsetRatio()
        {
            YOffsetRatio = _yOffsetCooldown / Duration;
        }
    }
}
