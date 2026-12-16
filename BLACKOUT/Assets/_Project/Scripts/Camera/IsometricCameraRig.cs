using UnityEngine;
using Unity.Cinemachine;

namespace Blackout.CameraRig
{
    [RequireComponent(typeof(CinemachineCamera))]
    public sealed class IsometricCameraRig : MonoBehaviour
    {
        [Header("Isometric Settings")]
        [SerializeField] private float _orthographicSize = 10f;
        [SerializeField] private float _minOrthographicSize = 5f;
        [SerializeField] private float _maxOrthographicSize = 20f;
        [SerializeField] private Vector3 _isometricRotation = new Vector3(30f, 45f, 0f);

        [Header("Follow Settings")]
        [SerializeField] private float _followDamping = 0.1f;
        [SerializeField] private Vector3 _followOffset = Vector3.zero;

        [Header("Pan Settings")]
        [SerializeField] private float _panSpeed = 20f;
        [SerializeField] private float _panDamping = 0.1f;
        [SerializeField] private bool _invertPanX = false;
        [SerializeField] private bool _invertPanY = false;

        [Header("Zoom Settings")]
        [SerializeField] private float _zoomSpeed = 5f;
        [SerializeField] private float _zoomDamping = 0.1f;

        private CinemachineCamera _cinemachineCamera;
        private CinemachineFollow _cinemachineFollow;
        private Transform _followTarget;
        private Vector3 _targetPosition;
        private float _targetOrthographicSize;
        private Vector3 _velocity = Vector3.zero;
        private float _zoomVelocity = 0f;

        public Transform FollowTarget
        {
            get => _followTarget;
            set
            {
                _followTarget = value;
                if (_cinemachineCamera != null)
                    _cinemachineCamera.Follow = value;
            }
        }

        public float OrthographicSize
        {
            get => _orthographicSize;
            set => _orthographicSize = Mathf.Clamp(value, _minOrthographicSize, _maxOrthographicSize);
        }

        private void Awake()
        {
            _cinemachineCamera = GetComponent<CinemachineCamera>();
            _cinemachineFollow = _cinemachineCamera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineFollow;

            if (_cinemachineFollow == null)
            {
                _cinemachineFollow = _cinemachineCamera.gameObject.AddComponent<CinemachineFollow>();
            }

            ConfigureCamera();
            _targetOrthographicSize = _orthographicSize;
            _targetPosition = transform.position;
        }

        private void ConfigureCamera()
        {
            // Set orthographic lens settings
            var lens = _cinemachineCamera.Lens;
            lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lens.OrthographicSize = _orthographicSize;
            _cinemachineCamera.Lens = lens;

            // Set camera rotation
            _cinemachineCamera.transform.rotation = Quaternion.Euler(_isometricRotation);

            // Configure follow offset
            if (_cinemachineFollow != null)
            {
                _cinemachineFollow.FollowOffset = _followOffset;
                // Cinemachine 3 uses TrackerSettings.PositionDamping for damping
                var settings = _cinemachineFollow.TrackerSettings;
                settings.PositionDamping = Vector3.one * _followDamping;
                _cinemachineFollow.TrackerSettings = settings;
            }
        }

        private void LateUpdate()
        {
            HandleFollow();
            HandleZoom();
        }

        private void HandleFollow()
        {
            if (_followTarget == null)
                return;

            Vector3 targetPos = _followTarget.position + _followOffset;
            _targetPosition = Vector3.SmoothDamp(_targetPosition, targetPos, ref _velocity, _followDamping);
            transform.position = _targetPosition;
        }

        public void Pan(Vector2 delta)
        {
            if (delta == Vector2.zero)
                return;

            float x = _invertPanX ? -delta.x : delta.x;
            float y = _invertPanY ? -delta.y : delta.y;

            Vector3 panDirection = new Vector3(x, 0f, y);
            panDirection = transform.rotation * panDirection;
            panDirection.y = 0f;

            _targetPosition += panDirection * _panSpeed * Time.deltaTime;
        }

        public void Zoom(float delta)
        {
            if (Mathf.Approximately(delta, 0f))
                return;

            _targetOrthographicSize = Mathf.Clamp(
                _targetOrthographicSize - delta * _zoomSpeed,
                _minOrthographicSize,
                _maxOrthographicSize
            );
        }

        private void HandleZoom()
        {
            var lens = _cinemachineCamera.Lens;
            if (!Mathf.Approximately(lens.OrthographicSize, _targetOrthographicSize))
            {
                lens.OrthographicSize = Mathf.SmoothDamp(
                    lens.OrthographicSize,
                    _targetOrthographicSize,
                    ref _zoomVelocity,
                    _zoomDamping
                );
                _cinemachineCamera.Lens = lens;
            }
        }

        public void SnapToTarget()
        {
            if (_followTarget != null)
            {
                _targetPosition = _followTarget.position + _followOffset;
                transform.position = _targetPosition;
                _velocity = Vector3.zero;
            }
        }

        private void OnValidate()
        {
            _orthographicSize = Mathf.Clamp(_orthographicSize, _minOrthographicSize, _maxOrthographicSize);

            if (_cinemachineCamera != null)
            {
                var lens = _cinemachineCamera.Lens;
                lens.OrthographicSize = _orthographicSize;
                _cinemachineCamera.Lens = lens;
            }
        }
    }
}