using UnityEngine;
using Blackout.Core;

namespace Blackout.DayNight
{
    public sealed class DayNightCycle : MonoBehaviour
    {
        [Header("Sun Settings")]
        [SerializeField] private Light _sunLight;
        [SerializeField] private float _sunRotationSpeed = 1f; // degrees per second (360°/dayLength)

        [Header("Light Gradient")]
        [SerializeField] private Gradient _sunColorGradient;
        [SerializeField] private AnimationCurve _sunIntensityCurve;

        [Header("Ambient Settings")]
        [SerializeField] private Gradient _ambientLightGradient;
        [SerializeField] private float _ambientIntensityMultiplier = 1f;

        [Header("Fog Settings")]
        [SerializeField] private Gradient _fogColorGradient;
        [SerializeField] private AnimationCurve _fogDensityCurve;

        private ITimeOfDayService _timeOfDayService;
        private Quaternion _initialSunRotation;

        private void Awake()
        {
            if (_sunLight == null)
                _sunLight = GetComponent<Light>();

            if (_sunLight == null)
                _sunLight = FindFirstObjectByType<Light>();

            _initialSunRotation = _sunLight != null ? _sunLight.transform.rotation : Quaternion.identity;

            SetupDefaultGradients();
        }

        private void Start()
        {
            var locator = ServiceLocator.Instance;
            if (locator.TryResolve(out ITimeOfDayService service))
            {
                _timeOfDayService = service;
                _timeOfDayService.OnTimeChanged += OnTimeChanged;
                UpdateCycle(_timeOfDayService.TimeOfDay01);
            }
        }

        private void OnDestroy()
        {
            if (_timeOfDayService != null)
                _timeOfDayService.OnTimeChanged -= OnTimeChanged;
        }

        private void OnTimeChanged(float timeOfDay01)
        {
            UpdateCycle(timeOfDay01);
        }

        private void UpdateCycle(float timeOfDay01)
        {
            if (_sunLight != null)
            {
                float sunAngle = timeOfDay01 * 360f - 90f;
                _sunLight.transform.rotation = _initialSunRotation * Quaternion.Euler(sunAngle, 0f, 0f);

                if (_sunColorGradient != null)
                    _sunLight.color = _sunColorGradient.Evaluate(timeOfDay01);

                if (_sunIntensityCurve != null)
                    _sunLight.intensity = _sunIntensityCurve.Evaluate(timeOfDay01);
            }

            if (_ambientLightGradient != null)
            {
                RenderSettings.ambientLight = _ambientLightGradient.Evaluate(timeOfDay01) * _ambientIntensityMultiplier;
            }

            if (_fogColorGradient != null)
            {
                RenderSettings.fogColor = _fogColorGradient.Evaluate(timeOfDay01);
            }

            if (_fogDensityCurve != null)
            {
                RenderSettings.fogDensity = _fogDensityCurve.Evaluate(timeOfDay01);
            }
        }

        private void SetupDefaultGradients()
        {
            if (_sunColorGradient == null || _sunColorGradient.colorKeys.Length == 0)
            {
                _sunColorGradient = new Gradient
                {
                    colorKeys = new GradientColorKey[]
                    {
                        new GradientColorKey(new Color(0.1f, 0.1f, 0.2f), 0f),      // Midnight
                        new GradientColorKey(new Color(1f, 0.5f, 0.2f), 0.25f),     // Dawn
                        new GradientColorKey(new Color(1f, 0.95f, 0.8f), 0.5f),     // Noon
                        new GradientColorKey(new Color(1f, 0.5f, 0.2f), 0.75f),     // Dusk
                        new GradientColorKey(new Color(0.1f, 0.1f, 0.2f), 1f)       // Midnight
                    },
                    alphaKeys = new GradientAlphaKey[]
                    {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(1f, 1f)
                    }
                };
            }

            if (_sunIntensityCurve == null || _sunIntensityCurve.length == 0)
            {
                _sunIntensityCurve = new AnimationCurve(
                    new Keyframe(0f, 0f),       // Midnight
                    new Keyframe(0.25f, 0.5f),  // Dawn
                    new Keyframe(0.5f, 1.5f),   // Noon
                    new Keyframe(0.75f, 0.5f),  // Dusk
                    new Keyframe(1f, 0f)        // Midnight
                );
            }

            if (_ambientLightGradient == null || _ambientLightGradient.colorKeys.Length == 0)
            {
                _ambientLightGradient = new Gradient
                {
                    colorKeys = new GradientColorKey[]
                    {
                        new GradientColorKey(new Color(0.05f, 0.05f, 0.1f), 0f),
                        new GradientColorKey(new Color(0.3f, 0.2f, 0.15f), 0.25f),
                        new GradientColorKey(new Color(0.6f, 0.55f, 0.5f), 0.5f),
                        new GradientColorKey(new Color(0.3f, 0.2f, 0.15f), 0.75f),
                        new GradientColorKey(new Color(0.05f, 0.05f, 0.1f), 1f)
                    },
                    alphaKeys = new GradientAlphaKey[]
                    {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(1f, 1f)
                    }
                };
            }

            if (_fogColorGradient == null || _fogColorGradient.colorKeys.Length == 0)
            {
                _fogColorGradient = new Gradient
                {
                    colorKeys = new GradientColorKey[]
                    {
                        new GradientColorKey(new Color(0.02f, 0.02f, 0.05f), 0f),
                        new GradientColorKey(new Color(0.4f, 0.3f, 0.2f), 0.25f),
                        new GradientColorKey(new Color(0.7f, 0.65f, 0.6f), 0.5f),
                        new GradientColorKey(new Color(0.4f, 0.3f, 0.2f), 0.75f),
                        new GradientColorKey(new Color(0.02f, 0.02f, 0.05f), 1f)
                    },
                    alphaKeys = new GradientAlphaKey[]
                    {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(1f, 1f)
                    }
                };
            }

            if (_fogDensityCurve == null || _fogDensityCurve.length == 0)
            {
                _fogDensityCurve = new AnimationCurve(
                    new Keyframe(0f, 0.02f),      // Midnight
                    new Keyframe(0.25f, 0.01f),   // Dawn
                    new Keyframe(0.5f, 0.005f),   // Noon
                    new Keyframe(0.75f, 0.01f),   // Dusk
                    new Keyframe(1f, 0.02f)       // Midnight
                );
            }
        }

        private void OnValidate()
        {
            if (Application.isPlaying && _timeOfDayService != null)
            {
                UpdateCycle(_timeOfDayService.TimeOfDay01);
            }
        }
    }
}