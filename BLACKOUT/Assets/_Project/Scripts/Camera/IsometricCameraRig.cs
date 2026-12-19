using UnityEngine;
using Unity.Cinemachine;

namespace Blackout.CameraRig
{
    /// <summary>
    /// Single writer for the camera's world position: this rig positions the
    /// CinemachineCamera transform itself (pan + follow). Cinemachine provides
    /// the orthographic lens and the Brain; no CM3 body component drives
    /// position, so nothing else fights this script for transform.position.
    /// While panning, follow is suspended and resumes after an idle delay.
    /// </summary>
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
        [SerializeField] private float _followResumeDelay = 2f;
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
        [SerializeField] private Transform _followTarget;
        private Vector3 _targetPosition;
        private float _targetOrthographicSize;
        private Vector3 _velocity = Vector3.zero;
        private float _zoomVelocity = 0f;
        private bool _followSuspended;
        private float _panIdleTimer;

        public Transform FollowTarget
        {
            get => _followTarget;
            set
            {
                _followTarget = value;
                _followSuspended = false; // a newly assigned target re-engages follow
            }
        }

        public bool IsFollowing => _followTarget != null && !_followSuspended;

        public float OrthographicSize
        {
            get => _orthographicSize;
            set => _orthographicSize = Mathf.Clamp(value, _minOrthographicSize, _maxOrthographicSize);
        }

        private void Awake()
        {
            _cinemachineCamera = GetComponent<CinemachineCamera>();
            ConfigureCamera();
            _targetOrthographicSize = _orthographicSize;
            _targetPosition = transform.position;
        }

        private void ConfigureCamera()
        {
            var lens = _cinemachineCamera.Lens;
            lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lens.OrthographicSize = _orthographicSize;
            _cinemachineCamera.Lens = lens;

            _cinemachineCamera.transform.rotation = Quaternion.Euler(_isometricRotation);

            // Single-writer rule: the rig owns world position. Ensure no CM3
            // procedural body contends for transform.position.
            _cinemachineCamera.Follow = null;

            var strayBody = GetComponent<CinemachineFollow>();
            if (strayBody != null)
                Destroy(strayBody);
        }

        private void LateUpdate()
        {
            HandlePosition();
            HandleZoom();
        }

        private void HandlePosition()
        {
            if (_followSuspended)
            {
                // Free pan: smooth toward the accumulated pan target.
                _panIdleTimer += Time.deltaTime;

                if (_panIdleTimer >= _followResumeDelay && _followTarget != null)
                {
                    _followSuspended = false;
                    _targetPosition = _followTarget.position + _followOffset - transform.forward * 38f;
                }
                else
                {
                    transform.position = Vector3.SmoothDamp(
                        transform.position, _targetPosition, ref _velocity, _panDamping);
                }
            }
            else if (_followTarget != null)
            {
                _targetPosition = _followTarget.position + _followOffset - transform.forward * 38f;
                transform.position = Vector3.SmoothDamp(
                    transform.position, _targetPosition, ref _velocity, _followDamping);
            }
            else
            {
                // No follow target: plain free camera — apply the pan/zoom target.
                transform.position = Vector3.SmoothDamp(
                    transform.position, _targetPosition, ref _velocity, _panDamping);
            }
        }

        public void Pan(Vector2 delta)
        {
            if (delta == Vector2.zero)
                return;

            if (_followTarget != null && !_followSuspended)
            {
                // Entering free-pan: seed the pan target from the live position.
                _followSuspended = true;
                _panIdleTimer = 0f;
                _targetPosition = transform.position;
                _velocity = Vector3.zero;
            }

            float x = _invertPanX ? -delta.x : delta.x;
            float y = _invertPanY ? -delta.y : delta.y;

            Vector3 panDirection = new Vector3(x, 0f, y);
            panDirection = transform.rotation * panDirection;
            panDirection.y = 0f;

            _panIdleTimer = 0f;
            _targetPosition -= panDirection * (_panSpeed * 0.1f);
            var center = _targetPosition + transform.forward * 38f;
            center.x = Mathf.Clamp(center.x,-24,24);
            center.z = Mathf.Clamp(center.z,-24,24);
            _targetPosition = center - transform.forward * 38f;
        }

        public void Zoom(float delta)
        {
            if (Mathf.Approximately(delta, 0f))
                return;

            _targetOrthographicSize = Mathf.Clamp(
                _targetOrthographicSize - Mathf.Clamp(delta,-0.35f,0.35f) * _zoomSpeed,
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
                _targetPosition = _followTarget.position + _followOffset - transform.forward * 38f;
                transform.position = _targetPosition;
                _velocity = Vector3.zero;
                _followSuspended = false;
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
