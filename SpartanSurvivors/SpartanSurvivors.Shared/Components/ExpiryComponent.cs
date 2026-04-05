using System;

namespace SpartanSurvivors.Shared.Components
{
    public class Expiry
    {
        public Expiry(double timeRemaining, bool autoDestroy = true)
        {
            TimeRemaining = timeRemaining;
            AutoDestroy = autoDestroy;
        }

        public double TimeRemaining;
        public bool AutoDestroy;

        public Action OnExpiry = null;
    }
}
