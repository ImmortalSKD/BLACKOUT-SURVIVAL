using System;

namespace Blackout.Core
{
    public interface ITimeOfDayService
    {
        float TimeOfDay01 { get; }
        float DayLengthSeconds { get; }
        bool IsPaused { get; set; }
        event Action<float> OnTimeChanged;
        event Action<int> OnDayChanged;
        void SetTimeOfDay(float time01);
        void SetDayLength(float seconds);
        void AdvanceTime(float deltaTime);
    }
}