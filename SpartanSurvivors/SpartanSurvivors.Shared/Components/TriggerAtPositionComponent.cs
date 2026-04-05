using System;

namespace SpartanSurvivors.Shared.Components
{
    public class TriggerAtTargetPositionYComponent
    {
        public TriggerAtTargetPositionYComponent(float targetPosition)
        {
            TargetPosition = targetPosition;
        }

        public float TargetPosition;
        public bool Called = false;

        public Action OnTargetPosition = null;
    }
}
