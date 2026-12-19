using UnityEngine;
using Blackout.Core;

namespace Blackout.DayNight
{
    public sealed class DayNightCycle : MonoBehaviour
    {
        [Header("Sun Settings")]
        [SerializeField] private Light _sunLight;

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
                _sunLight = FindAnyObjectByType<Light>();

            _initialSunRotation = _sunLight != null ? _sunLight.transform.rotation : Quaternion.identity;

            SetupDefaultGradients();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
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
                _sunLight.transform.rotation = Quaternion.Euler(Mathf.Max(12f, Mathf.Sin(sunAngle * Mathf.Deg2Rad) * 56f), -42f, 0f);

                if (_sunColorGradient != null)
                    _sunLight.color = Color.Lerp(new Color(1f,.53f,.29f),new Color(1f,.91f,.75f),
                        Mathf.Clamp01(Mathf.Sin(sunAngle * Mathf.Deg2Rad) * 1.4f));

                if (_sunIntensityCurve != null)
                    _sunLight.intensity = Mathf.Max(.05f, Mathf.Clamp01(Mathf.Sin(sunAngle * Mathf.Deg2Rad)*2f+.17f)*1.65f);
            }

            if (_ambientLightGradient != null)
            {
                float day = Mathf.Clamp01(Mathf.Sin((timeOfDay01 - 0.25f) * Mathf.PI * 2) * 3f);
                RenderSettings.ambientLight = Color.Lerp(new Color(.22f,.31f,.45f),new Color(.68f,.71f,.76f),day) * _ambientIntensityMultiplier;
            }

            if (_fogColorGradient != null)
            {
                RenderSettings.fogColor = Color.Lerp(new Color(.035f,.08f,.14f),new Color(.63f,.59f,.52f),
                    Mathf.Clamp01(Mathf.Sin((timeOfDay01 - 0.25f) * Mathf.PI * 2) * 3f));
            }

            if (_fogDensityCurve != null)
            {
                RenderSettings.fogDensity = 0.0045f;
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
