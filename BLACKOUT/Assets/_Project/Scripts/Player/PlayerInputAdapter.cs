using Blackout.CameraRig;
using Blackout.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Blackout.Player
{
    public sealed class PlayerInputAdapter : MonoBehaviour
    {
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private IsometricCameraRig _cameraRig;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private LayerMask _groundLayer = -1;
        [SerializeField] private float _raycastDistance = 100;
        private Camera view;
        private InputAction move;
        private Vector2 start;
        private bool tap;
        private float next;
        private readonly List<RaycastResult> hits = new();
        private ITimeOfDayService clock;

        private void Start()
        {
            view = Camera.main;
            move = _inputActions.FindAction("Player/Move");
            move.Enable();
            ServiceLocator.Instance.TryResolve(out clock);
        }
        private void OnDestroy() => move?.Disable();

        private bool OnUI(Vector2 position)
        {
            var events = EventSystem.current;
            if (!events) return false;
            events.RaycastAll(new PointerEventData(events) { position = position },hits);
            return hits.Count > 0;
        }

        private void Update()
        {
            if (!view || clock == null || clock.IsPaused) { tap = false; return; }
            var input = move.ReadValue<Vector2>();
            if (input != Vector2.zero && Time.time >= next)
            {
                Vector3 dir = Quaternion.Euler(0,view.transform.eulerAngles.y,0) * new Vector3(input.x,0,input.y);
                _playerController.SetDestination(transform.position + dir * 1.6f);
                next = Time.time + 0.14f;
            }
            var pointer = Pointer.current;
            if (pointer == null) return;
            Vector2 p = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame) { start = p; tap = !OnUI(p); }
            if (Touchscreen.current != null && Touchscreen.current.touches[1].isInProgress) tap = false;
            if ((p-start).sqrMagnitude > 225) tap = false;
            if (!tap || !pointer.press.wasReleasedThisFrame) return;
            tap = false;
            if (OnUI(p) || !Physics.Raycast(view.ScreenPointToRay(p),out var hit,_raycastDistance,_groundLayer)) return;
            var node = hit.collider.GetComponent<IInteractable>();
            if (node != null) _playerController.SetDestinationWithInteraction(hit.collider.transform.position,node);
            else _playerController.SetDestination(hit.point);
        }
    }
}
