using UnityEngine;
using Blackout.Core;

namespace Blackout.DayNight
{
    public sealed class SkyboxController : MonoBehaviour
    {
        [Header("Skybox Materials")]
        [SerializeField] private Material _daySkybox;
        [SerializeField] private Material _nightSkybox;
        [SerializeField] private Material _dawnDuskSkybox;

        [Header("Transition")]
        [SerializeField] private float _transitionDuration = 5f;

        private ITimeOfDayService _timeOfDayService;
        private Material _currentSkybox;
        private Material _targetSkybox;
        private float _transitionProgress = 1f;

        private void Start()
        {
            var locator = ServiceLocator.Instance;
            if (locator.TryResolve(out ITimeOfDayService service))
            {
                _timeOfDayService = service;
                _timeOfDayService.OnTimeChanged += OnTimeChanged;
                UpdateSkybox(_timeOfDayService.TimeOfDay01);
            }
        }

        private void OnDestroy()
        {
            if (_timeOfDayService != null)
                _timeOfDayService.OnTimeChanged -= OnTimeChanged;
        }

        private void Update()
        {
            if (_transitionProgress < 1f && _currentSkybox != null && _targetSkybox != null)
            {
                _transitionProgress += Time.deltaTime / _transitionDuration;
                _transitionProgress = Mathf.Clamp01(_transitionProgress);

                if (_currentSkybox.HasProperty("_Blend") && _targetSkybox.HasProperty("_Blend"))
                {
                    _currentSkybox.SetFloat("_Blend", _transitionProgress);
                }
                else
                {
                    RenderSettings.skybox.Lerp(_currentSkybox, _targetSkybox, _transitionProgress);
                }

                if (_transitionProgress >= 1f)
                {
                    _currentSkybox = _targetSkybox;
                    RenderSettings.skybox = _currentSkybox;
                }
            }
        }

        private void OnTimeChanged(float timeOfDay01)
        {
            UpdateSkybox(timeOfDay01);
        }

        private void UpdateSkybox(float timeOfDay01)
        {
            Material target = GetSkyboxForTime(timeOfDay01);

            if (target != _currentSkybox)
            {
                _targetSkybox = target;
                _transitionProgress = 0f;
            }
        }

        private Material GetSkyboxForTime(float timeOfDay01)
        {
            if (timeOfDay01 >= 0.2f && timeOfDay01 < 0.3f) // Dawn
                return _dawnDuskSkybox ?? _daySkybox;
            else if (timeOfDay01 >= 0.3f && timeOfDay01 < 0.7f) // Day
                return _daySkybox;
            else if (timeOfDay01 >= 0.7f && timeOfDay01 < 0.8f) // Dusk
                return _dawnDuskSkybox ?? _nightSkybox;
            else // Night
                return _nightSkybox;
        }

        public void SetSkyboxMaterials(Material day, Material night, Material dawnDusk = null)
        {
            _daySkybox = day;
            _nightSkybox = night;
            _dawnDuskSkybox = dawnDusk;

            if (_timeOfDayService != null)
                UpdateSkybox(_timeOfDayService.TimeOfDay01);
        }
    }
}