using System;

namespace SpartanSurvivors.Shared.Components
{
    public class ShieldComponent : HealthComponent
    {
        private int _shieldPoints;
        private int _maximumShieldPoints;
        private int _maximumShieldPointsBonus = 0;

        private int _overshieldPoints = 0;
        private int _overshieldMaximumPoints = 0;
        private int _overshieldDecayValue = 0;
        private float _overshieldDelay = 0;
        private float _overshieldTimer = 0;

        public int ShieldPoints
        {
            get { return _shieldPoints; }
            set
            {
                _shieldPoints = value;
                CalculateShieldRatios();
            }
        }

        public int MaximumShieldPoints
        {
            get { return _maximumShieldPoints + _maximumShieldPointsBonus; }
            set
            {
                _maximumShieldPoints = value;
                CalculateShieldRatios();
            }
        }

        public int DefaultMaximumShieldPoints
        {
            get { return _maximumShieldPoints; }
            set
            {
                _maximumShieldPoints = value;
                CalculateShieldRatios();
            }
        }

        public int MaximumShieldPointsBonus
        {
            get { return _maximumShieldPointsBonus; }
            set
            {
                _maximumShieldPointsBonus = value;
                CalculateShieldRatios();
            }
        }

        public int OvershieldPoints
        {
            get => _overshieldPoints;
            set
            {
                _overshieldPoints = value;
                CalculateShieldRatios();
            }
        }

        public int OvershieldMaximumPoints
        {
            get => _overshieldMaximumPoints;
            set
            {
                _overshieldMaximumPoints = value;
                CalculateShieldRatios();
            }
        }

        public int OvershieldDecayValue
        {
            get => _overshieldDecayValue;
            set => _overshieldDecayValue = value;
        }

        public float OvershieldDelay
        {
            get => _overshieldDelay;
            set => _overshieldDelay = value;
        }

        public float ShieldRatio { get; private set; }
        public float OvershieldRatio { get; private set; }

        public bool HaveShield => _shieldPoints > 0;
        public bool HaveOvershield => _overshieldPoints > 0;

        public override void AddDamage(int damage)
        {
            if (damage <= 0)
                return;

            TakeDamage = true;

            if (_overshieldPoints > 0)
            {
                _overshieldPoints -= damage;
                if (_overshieldPoints < 0)
                {
                    damage = -_overshieldPoints;
                    _overshieldPoints = 0;
                }
                else
                {
                    damage = 0;
                }
            }

            if (damage > 0 && _shieldPoints > 0)
            {
                _shieldPoints -= damage;
                if (_shieldPoints < 0)
                    _shieldPoints = 0;
            }
            else if (damage > 0)
            {
                base.AddDamage(damage);
            }

            CalculateShieldRatios();

            OnDamage?.Invoke(ShieldRatio, Ratio, OvershieldRatio);
        }

        public void AddShield(int shield)
        {
            _shieldPoints += shield;
            if (_shieldPoints > MaximumShieldPoints)
                _shieldPoints = MaximumShieldPoints;

            CalculateShieldRatios();
            OnDamage?.Invoke(ShieldRatio, Ratio, OvershieldRatio);
        }

        public void AddOvershield(int points, int maxPoints, int decayValue, float decayDelay)
        {
            _overshieldPoints = Math.Min(points, maxPoints);
            _overshieldMaximumPoints = maxPoints;
            _overshieldDecayValue = decayValue;
            _overshieldDelay = decayDelay;
            _overshieldTimer = 0;

            CalculateShieldRatios();
            OnDamage?.Invoke(ShieldRatio, Ratio, OvershieldRatio);
        }

        public void Update(Microsoft.Xna.Framework.GameTime gameTime)
        {
            if (_overshieldPoints <= 0 || _overshieldDecayValue <= 0)
                return;

            _overshieldTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            while (_overshieldTimer >= _overshieldDelay)
            {
                _overshieldTimer -= _overshieldDelay;
                _overshieldPoints -= _overshieldDecayValue;
                if (_overshieldPoints < 0)
                {
                    _overshieldPoints = 0;
                    break;
                }
            }

            CalculateShieldRatios();
            OnDamage?.Invoke(ShieldRatio, Ratio, OvershieldRatio);
        }

        protected void CalculateShieldRatios()
        {
            ShieldRatio = MaximumShieldPoints > 0 ? (float)_shieldPoints / MaximumShieldPoints : 0f;
            OvershieldRatio = _overshieldMaximumPoints > 0 ? (float)_overshieldPoints / _overshieldMaximumPoints : 0f;
        }

        public Action<float, float, float> OnDamage = null;
    }
}
