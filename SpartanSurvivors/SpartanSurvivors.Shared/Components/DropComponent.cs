using System;

namespace SpartanSurvivors.Shared.Components
{

    public enum DropType
    {
        HEALTH = 0,
        LEVEL_UP = 1,
        FALLOUT = 2,
        TELEPORT = 3,
        MAGNET = 4,
        DAMAGE_BOOST = 5,
        SPEED_BOOST = 6,
        OVERSHIELD = 7,
    };

    public class DropComponent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public DropType DropType { get; set; }

        public bool IsIndicatorVisible { get; set; } = false;
    }
}
