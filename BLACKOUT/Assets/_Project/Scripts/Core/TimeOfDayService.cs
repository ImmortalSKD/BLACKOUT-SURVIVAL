using System;

namespace Blackout.Core
{
    public sealed class TimeOfDayService : ITimeOfDayService
    {
        private const float DefaultDayLength = 600f;

        private float _timeOfDay01 = 0f;
        private float _dayLengthSeconds = DefaultDayLength;
        private int _currentDay;
        public int Day => _currentDay;
        public void Restore(int day, float fraction)
        {
            if (day < 0 || !float.IsFinite(fraction) || fraction < 0 || fraction >= 1)
                throw new ArgumentOutOfRangeException(nameof(day));
            _currentDay = day;
            SetTimeOfDay(fraction);
        }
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
            _timeOfDay01 = float.IsFinite(time01) ? Math.Clamp(time01, 0f, 1f) : 0f;
            OnTimeChanged?.Invoke(_timeOfDay01);
        }

        public void SetDayLength(float seconds)
        {
            _dayLengthSeconds = float.IsFinite(seconds) ? Math.Max(1f, seconds) : DefaultDayLength;
        }

        public void AdvanceTime(float deltaTime)
        {
            if (_isPaused || !float.IsFinite(deltaTime) || deltaTime <= 0 || deltaTime > _dayLengthSeconds * 1000)
                return;

            float previousTime = _timeOfDay01;
            _timeOfDay01 += deltaTime / _dayLengthSeconds;

            while (_timeOfDay01 >= 1f)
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
