using UnityEngine;
using UnityEngine.AI;
using Blackout.Core;

namespace Blackout.Player
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class PlayerController : MonoBehaviour, IPlayerController
    {
        [Header("Movement Settings")]
        [SerializeField] private float _stoppingDistance = 0.5f;
        [SerializeField] private float _interactionRange = 1.5f;
        [SerializeField] private LayerMask _groundLayer = -1;
        [SerializeField] private LayerMask _interactableLayer = -1;

        private NavMeshAgent _agent;
        private Vector3 _currentDestination;
        private bool _hasDestination = false;
        private IInteractable _targetInteractable;

        public Vector3 CurrentDestination => _currentDestination;
        public bool IsMoving => _hasDestination && _agent != null && _agent.pathPending == false && _agent.remainingDistance > _stoppingDistance;

        public event Action OnDestinationReached;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.stoppingDistance = _stoppingDistance;
            _agent.autoBraking = true;
        }

        private void Update()
        {
            if (_hasDestination && !_agent.pathPending)
            {
                float distance = _agent.remainingDistance;

                if (distance <= _stoppingDistance)
                {
                    OnDestinationReached?.Invoke();
                    _hasDestination = false;

                    if (_targetInteractable != null)
                    {
                        _targetInteractable.Interact(this);
                        _targetInteractable = null;
                    }
                }
            }
        }

        public void SetDestination(Vector3 worldPosition)
        {
            if (_agent == null)
                return;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(worldPosition, out hit, 2f, NavMesh.AllAreas))
            {
                _currentDestination = hit.position;
                _agent.SetDestination(_currentDestination);
                _hasDestination = true;
                _targetInteractable = null;
            }
            else
            {
                Debug.LogWarning($"[PlayerController] Could not find valid NavMesh position near {worldPosition}");
            }
        }

        public void SetDestinationWithInteraction(Vector3 worldPosition, IInteractable interactable)
        {
            if (_agent == null)
                return;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(worldPosition, out hit, 2f, NavMesh.AllAreas))
            {
                _currentDestination = hit.position;
                _agent.SetDestination(_currentDestination);
                _hasDestination = true;
                _targetInteractable = interactable;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_hasDestination)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(_currentDestination, _stoppingDistance);
                Gizmos.DrawLine(transform.position, _currentDestination);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _interactionRange);
        }
    }
}