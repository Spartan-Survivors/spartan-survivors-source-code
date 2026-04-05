namespace SpartanSurvivors.Shared.Components
{
    public class OpaqueEffectComponent
    {
        public double StateTransitionDelay = 0;
        public float TakeDamageDuration;
        public float TakeDamageDeathDuration;

        public OpaqueEffectComponent(float takeDamageDuration, float takeDamageDeathDuration)
        {
            TakeDamageDuration = takeDamageDuration;
            TakeDamageDeathDuration = takeDamageDeathDuration;
        }
    }
}
