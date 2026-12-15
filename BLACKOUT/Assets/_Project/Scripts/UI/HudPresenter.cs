using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Blackout.Core;

namespace Blackout.UI
{
    public sealed class HudPresenter : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _dayCounterText;
        [SerializeField] private TextMeshProUGUI _timeOfDayText;
        [SerializeField] private TextMeshProUGUI _resourceTickerText;
        [SerializeField] private Image _timeOfDayDial;
        [SerializeField] private GameObject _hudRoot;

        private ITimeOfDayService _timeOfDayService;
        private int _lastDay = -1;

        private void Start()
        {
            var locator = ServiceLocator.Instance;
            if (locator.TryResolve(out ITimeOfDayService service))
            {
                _timeOfDayService = service;
                _timeOfDayService.OnTimeChanged += OnTimeChanged;
                _timeOfDayService.OnDayChanged += OnDayChanged;

                UpdateDisplay(_timeOfDayService.TimeOfDay01, _timeOfDayService.IsPaused ? 0 : 1);
            }

            if (_hudRoot != null)
                _hudRoot.SetActive(true);
        }

        private void OnDestroy()
        {
            if (_timeOfDayService != null)
            {
                _timeOfDayService.OnTimeChanged -= OnTimeChanged;
                _timeOfDayService.OnDayChanged -= OnDayChanged;
            }
        }

        private void Update()
        {
            if (_timeOfDayService != null)
            {
                UpdateDisplay(_timeOfDayService.TimeOfDay01);
            }
        }

        private void OnTimeChanged(float timeOfDay01)
        {
            UpdateDisplay(timeOfDay01);
        }

        private void OnDayChanged(int day)
        {
            UpdateDayCounter(day);
        }

        private void UpdateDisplay(float timeOfDay01, float paused = -1f)
        {
            UpdateTimeOfDayText(timeOfDay01);
            UpdateTimeDial(timeOfDay01);
        }

        private void UpdateDayCounter(int day)
        {
            if (_dayCounterText != null && day != _lastDay)
            {
                _dayCounterText.text = $"Day {day + 1}";
                _lastDay = day;
            }
        }

        private void UpdateTimeOfDayText(float timeOfDay01)
        {
            if (_timeOfDayText == null)
                return;

            float hours = timeOfDay01 * 24f;
            int hour = Mathf.FloorToInt(hours);
            int minute = Mathf.FloorToInt((hours - hour) * 60f);

            string period = hour >= 12 ? "PM" : "AM";
            int displayHour = hour % 12;
            if (displayHour == 0) displayHour = 12;

            _timeOfDayText.text = $"{displayHour:D2}:{minute:D2} {period}";
        }

        private void UpdateTimeDial(float timeOfDay01)
        {
            if (_timeOfDayDial != null)
            {
                _timeOfDayDial.fillAmount = timeOfDay01;
            }
        }

        public void SetResourceTicker(string text)
        {
            if (_resourceTickerText != null)
                _resourceTickerText.text = text;
        }

        public void SetHudVisible(bool visible)
        {
            if (_hudRoot != null)
                _hudRoot.SetActive(visible);
        }
    }
}