using UnityEngine;
using UnityEngine.InputSystem;
using Blackout.CameraRig;

namespace Blackout.CameraRig
{
    public sealed class CameraInputHandler : MonoBehaviour
    {
        [SerializeField] private IsometricCameraRig _cameraRig;
        [SerializeField] private InputActionAsset _inputActions;

        private InputAction _panAction;
        private InputAction _zoomAction;
        private InputAction _mousePositionAction;
        private InputAction _touchAction;

        private Vector2 _lastMousePosition;
        private bool _isPanning = false;
        private int _touchCount = 0;
        private Vector2 _firstTouchPosition;
        private float _initialPinchDistance = 0f;

        private void Awake()
        {
            if (_cameraRig == null)
                _cameraRig = FindAnyObjectByType<IsometricCameraRig>();

            if (_inputActions != null)
            {
                _panAction = _inputActions.FindAction("Pan");
                _zoomAction = _inputActions.FindAction("Zoom");
                _mousePositionAction = _inputActions.FindAction("MousePosition");
                _touchAction = _inputActions.FindAction("TouchPosition");
            }
        }

        private void OnEnable()
        {
            if (_panAction != null)
            {
                _panAction.Enable();
                _panAction.performed += OnPanPerformed;
                _panAction.canceled += OnPanCanceled;
            }

            if (_zoomAction != null)
                _zoomAction.Enable();

            if (_mousePositionAction != null)
                _mousePositionAction.Enable();

            if (_touchAction != null)
                _touchAction.Enable();
        }

        private void OnDisable()
        {
            if (_panAction != null)
            {
                _panAction.performed -= OnPanPerformed;
                _panAction.canceled -= OnPanCanceled;
                _panAction.Disable();
            }

            if (_zoomAction != null)
                _zoomAction.Disable();

            if (_mousePositionAction != null)
                _mousePositionAction.Disable();

            if (_touchAction != null)
                _touchAction.Disable();
        }

        private void Update()
        {
            HandleZoom();
            HandleEdgePan();
            HandleTouch();
        }

        private void OnPanPerformed(InputAction.CallbackContext context)
        {
            _isPanning = true;
            if (_mousePositionAction != null)
                _lastMousePosition = _mousePositionAction.ReadValue<Vector2>();
        }

        private void OnPanCanceled(InputAction.CallbackContext context)
        {
            _isPanning = false;
        }

        private void HandleZoom()
        {
            if (_zoomAction == null || _cameraRig == null)
                return;

            float zoomDelta = _zoomAction.ReadValue<float>();
            if (!Mathf.Approximately(zoomDelta, 0f))
            {
                _cameraRig.Zoom(zoomDelta);
            }
        }

        private void HandleEdgePan()
        {
            if (_cameraRig == null || _mousePositionAction == null)
                return;

            if (_isPanning)
            {
                Vector2 currentMousePos = _mousePositionAction.ReadValue<Vector2>();
                Vector2 delta = currentMousePos - _lastMousePosition;
                _lastMousePosition = currentMousePos;

                if (delta != Vector2.zero)
                {
                    _cameraRig.Pan(delta * 0.01f);
                }
            }
        }

        private void HandleTouch()
        {
            if (_cameraRig == null || Touchscreen.current == null)
                return;

            var touches = Touchscreen.current.touches;
            int currentTouchCount = 0;

            for (int i = 0; i < touches.Count; i++)
            {
                if (touches[i].isInProgress)
                    currentTouchCount++;
            }

            if (currentTouchCount == 1 && _touchCount == 1)
            {
                var touch = touches[0];
                if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Vector2 delta = touch.delta.ReadValue();
                    _cameraRig.Pan(delta * 0.01f);
                }
            }
            else if (currentTouchCount == 2 && _touchCount == 2)
            {
                var touch0 = touches[0];
                var touch1 = touches[1];

                if (touch0.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved ||
                    touch1.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Vector2 pos0 = touch0.position.ReadValue();
                    Vector2 pos1 = touch1.position.ReadValue();
                    float currentDistance = Vector2.Distance(pos0, pos1);

                    if (_initialPinchDistance > 0f)
                    {
                        float delta = currentDistance - _initialPinchDistance;
                        _cameraRig.Zoom(delta * 0.01f);
                    }

                    _initialPinchDistance = currentDistance;
                }
            }
            else if (currentTouchCount == 2)
            {
                var touch0 = touches[0];
                var touch1 = touches[1];
                Vector2 pos0 = touch0.position.ReadValue();
                Vector2 pos1 = touch1.position.ReadValue();
                _initialPinchDistance = Vector2.Distance(pos0, pos1);
            }
            else
            {
                _initialPinchDistance = 0f;
            }

            _touchCount = currentTouchCount;
        }
    }
}