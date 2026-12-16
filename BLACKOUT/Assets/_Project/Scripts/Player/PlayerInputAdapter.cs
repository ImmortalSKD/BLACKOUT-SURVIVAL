using UnityEngine;
using UnityEngine.InputSystem;
using Blackout.Player;
using Blackout.CameraRig;
using Blackout.Core;

namespace Blackout.Player
{
    public sealed class PlayerInputAdapter : MonoBehaviour
    {
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private IsometricCameraRig _cameraRig;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private LayerMask _groundLayer = -1;
        [SerializeField] private float _raycastDistance = 100f;

        private InputAction _moveAction;
        private InputAction _interactAction;
        private InputAction _mousePositionAction;
        private InputAction _touchPositionAction;

        private Camera _mainCamera;
        private Vector2 _lastMoveInput;

        private void Awake()
        {
            if (_playerController == null)
                _playerController = GetComponent<PlayerController>();

            if (_cameraRig == null)
                _cameraRig = FindFirstObjectByType<IsometricCameraRig>();

            _mainCamera = Camera.main;

            if (_inputActions != null)
            {
                _moveAction = _inputActions.FindAction("Move");
                _interactAction = _inputActions.FindAction("Interact");
                _mousePositionAction = _inputActions.FindAction("MousePosition");
                _touchPositionAction = _inputActions.FindAction("TouchPosition");
            }
        }

        private void OnEnable()
        {
            if (_moveAction != null)
                _moveAction.Enable();

            if (_interactAction != null)
            {
                _interactAction.Enable();
                _interactAction.performed += OnInteractPerformed;
            }

            if (_mousePositionAction != null)
                _mousePositionAction.Enable();

            if (_touchPositionAction != null)
                _touchPositionAction.Enable();
        }

        private void OnDisable()
        {
            if (_moveAction != null)
                _moveAction.Disable();

            if (_interactAction != null)
            {
                _interactAction.performed -= OnInteractPerformed;
                _interactAction.Disable();
            }

            if (_mousePositionAction != null)
                _mousePositionAction.Disable();

            if (_touchPositionAction != null)
                _touchPositionAction.Disable();
        }

        private void Update()
        {
            HandleKeyboardMovement();
        }

        private void HandleKeyboardMovement()
        {
            if (_moveAction == null || _playerController == null)
                return;

            Vector2 moveInput = _moveAction.ReadValue<Vector2>();

            if (moveInput != Vector2.zero && moveInput != _lastMoveInput)
            {
                _lastMoveInput = moveInput;

                if (_cameraRig != null && _cameraRig.FollowTarget != null)
                {
                    Vector3 forward = _cameraRig.FollowTarget.forward;
                    Vector3 right = _cameraRig.FollowTarget.right;

                    forward.y = 0f;
                    right.y = 0f;
                    forward.Normalize();
                    right.Normalize();

                    Vector3 worldDirection = (forward * moveInput.y + right * moveInput.x).normalized;
                    Vector3 targetPosition = _playerController.transform.position + worldDirection * 10f;

                    _playerController.SetDestination(targetPosition);
                }
            }
        }

        private void OnInteractPerformed(InputAction.CallbackContext context)
        {
            if (_playerController == null || _mainCamera == null)
                return;

            Vector2 screenPos = Vector2.zero;
            bool isTouch = false;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
                isTouch = true;
            }
            else if (_mousePositionAction != null)
            {
                screenPos = _mousePositionAction.ReadValue<Vector2>();
            }
            else
            {
                return;
            }

            Ray ray = _mainCamera.ScreenPointToRay(screenPos);

            if (Physics.Raycast(ray, out RaycastHit hit, _raycastDistance, _groundLayer))
            {
                var interactable = hit.collider.GetComponent<IInteractable>();

                if (interactable != null)
                {
                    _playerController.SetDestinationWithInteraction(hit.point, interactable);
                }
                else
                {
                    _playerController.SetDestination(hit.point);
                }
            }
        }
    }
}