using System;

namespace SpartanSurvivors.Shared.Components
{
    public class HealthComponent
    {
        private int _points;
        private int _maximumPoints;
        private int _maximumPointsBonus = 0;

        public int Points
        {
            get { return _points; }
            set
            {
                _points = value;
                CalculateRatio();
            }
        }

        public int MaximumPoints
        {
            get { return _maximumPoints + _maximumPointsBonus; }
            set
            {
                _maximumPoints = value;
                CalculateRatio();
            }
        }

        public int DefaultMaximumPoints
        {
            get { return _maximumPoints; }
            set
            {
                _maximumPoints = value;
                CalculateRatio();
            }
        }

        public int MaximumPointsBonus
        {
            get { return _maximumPointsBonus; }
            set
            {
                _maximumPointsBonus = value;
                CalculateRatio();
            }
        }

        public string TakeDamageByWeaponId { get; set; }

        public float Ratio { get; private set; }

        public bool IsAlive => Points > 0;

        public virtual void AddDamage(int damage)
        {
            if (damage <= 0)
                return;

            TakeDamage = true;
            _points -= damage;
            if (_points < 0)
                _points = 0;
            CalculateRatio();
        }

        public void AddHealth(int health)
        {
            _points += health;
            if (_points > MaximumPoints)
                _points = MaximumPoints;
            CalculateRatio();
        }

        private void CalculateRatio()
        {
            Ratio = (float)_points / MaximumPoints;
        }

        public bool TakeDamage = false;
        public Action OnDeath = null;
    }
}
