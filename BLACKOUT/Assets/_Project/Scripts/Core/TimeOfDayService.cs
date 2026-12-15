using System;

namespace Blackout.Core
{
    public sealed class TimeOfDayService : ITimeOfDayService
    {
        private const float DefaultDayLength = 1200f; // 20 minutes

        private float _timeOfDay01 = 0f;
        private float _dayLengthSeconds = DefaultDayLength;
        private int _currentDay = 0;
        private bool _isPaused = false;

        public float TimeOfDay01 => _timeOfDay01;
        public float DayLengthSeconds => _dayLengthSeconds;
        public bool IsPaused
        {
            get => _isPaused;
            set => _isPaused = value;
        }

        public event Action<float> OnTimeChanged;
        public event Action<int> OnDayChanged;

        public void SetTimeOfDay(float time01)
        {
            _timeOfDay01 = Math.Clamp(time01, 0f, 1f);
            OnTimeChanged?.Invoke(_timeOfDay01);
        }

        public void SetDayLength(float seconds)
        {
            _dayLengthSeconds = Math.Max(1f, seconds);
        }

        public void AdvanceTime(float deltaTime)
        {
            if (_isPaused || _dayLengthSeconds <= 0f)
                return;

            float previousTime = _timeOfDay01;
            _timeOfDay01 += deltaTime / _dayLengthSeconds;

            if (_timeOfDay01 >= 1f)
            {
                _timeOfDay01 -= 1f;
                _currentDay++;
                OnDayChanged?.Invoke(_currentDay);
            }

            if (Math.Abs(_timeOfDay01 - previousTime) > float.Epsilon)
            {
                OnTimeChanged?.Invoke(_timeOfDay01);
            }
        }
    }
}