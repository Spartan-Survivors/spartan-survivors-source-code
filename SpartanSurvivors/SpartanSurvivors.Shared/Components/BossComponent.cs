using System;

namespace SpartanSurvivors.Shared.Components
{
    public class BossComponent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public float Offset { get; set; } = 0.0f;
    }
}
