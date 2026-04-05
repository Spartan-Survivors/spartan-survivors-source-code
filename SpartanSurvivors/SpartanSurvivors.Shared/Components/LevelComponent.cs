using System;

namespace SpartanSurvivors.Shared.Components
{
    public class LevelComponent
    {
        private int _points;
        private int _maximumPoints;
        public int Level { get; set; } = 1;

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
            get { return _maximumPoints; }
            set
            {
                _maximumPoints = value;
                CalculateRatio();
            }
        }

        public float Ratio { get; private set; }

        public void AddXP(int xp)
        {
            _points += xp;
            if (_points >= _maximumPoints)
            {
                // Level up
                Level += 1;
                _points -= _maximumPoints;
                _maximumPoints = (int)(_maximumPoints * ResourceManager.XP_MULTIPLICATOR);

                if (OnLevelUp != null)
                    OnLevelUp(Level, _points);
            }
            CalculateRatio();

            if (OnPoints != null)
                OnPoints(_points, Ratio);
        }

        private void CalculateRatio()
        {
            Ratio = (float)_points / MaximumPoints;
        }

        public Action<int, int> OnLevelUp = null;
        public Action<int, float> OnPoints = null;
    }
}
