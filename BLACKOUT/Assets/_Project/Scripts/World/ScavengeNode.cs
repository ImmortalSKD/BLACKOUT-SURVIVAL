using UnityEngine;
using Blackout.Player;
using Blackout.Core;

namespace Blackout.World
{
    public sealed class ScavengeNode : MonoBehaviour, IInteractable
    {
        [Header("Scavenge Settings")]
        [SerializeField] private string _nodeId = "scavenge_node";
        [SerializeField] private int _maxInteractions = 3;
        [SerializeField] private float _interactionCooldown = 1f;
        [SerializeField] private GameObject _visualFeedback;

        private int _currentInteractions = 0;
        private float _lastInteractionTime = -1f;
        private IEventBus _eventBus;

        public string InteractionPrompt => $"Scavenge ({_maxInteractions - _currentInteractions} remaining)";

        private void Awake()
        {
            if (string.IsNullOrEmpty(_nodeId))
                _nodeId = $"scavenge_{GetInstanceID()}";
        }

        private void Start()
        {
            var locator = ServiceLocator.Instance;
            if (locator.TryResolve(out IEventBus bus))
                _eventBus = bus;
        }

        public bool CanInteract(IPlayerController player)
        {
            if (_currentInteractions >= _maxInteractions)
                return false;

            if (Time.time - _lastInteractionTime < _interactionCooldown)
                return false;

            return true;
        }

        public void Interact(IPlayerController player)
        {
            if (!CanInteract(player))
                return;

            _currentInteractions++;
            _lastInteractionTime = Time.time;

            Debug.Log($"[ScavengeNode] Interacted with {_nodeId}: {_currentInteractions}/{_maxInteractions}");

            if (_visualFeedback != null)
            {
                var feedback = Instantiate(_visualFeedback, transform.position + Vector3.up, Quaternion.identity);
                Destroy(feedback, 1f);
            }

            _eventBus?.Publish(new ScavengeNodeInteractedEvent
            {
                NodeId = _nodeId,
                InteractionCount = _currentInteractions,
                MaxInteractions = _maxInteractions,
                Position = transform.position
            });

            if (_currentInteractions >= _maxInteractions)
            {
                DepleteNode();
            }
        }

        private void DepleteNode()
        {
            Debug.Log($"[ScavengeNode] {_nodeId} depleted, removing");

            _eventBus?.Publish(new ScavengeNodeDepletedEvent
            {
                NodeId = _nodeId,
                Position = transform.position
            });

            Destroy(gameObject);
        }

        public readonly struct ScavengeNodeInteractedEvent : IEquatable<ScavengeNodeInteractedEvent>
        {
            public string NodeId;
            public int InteractionCount;
            public int MaxInteractions;
            public Vector3 Position;

            public bool Equals(ScavengeNodeInteractedEvent other) => NodeId == other.NodeId;
            public override bool Equals(object obj) => obj is ScavengeNodeInteractedEvent other && Equals(other);
            public override int GetHashCode() => NodeId?.GetHashCode() ?? 0;
        }

        public readonly struct ScavengeNodeDepletedEvent : IEquatable<ScavengeNodeDepletedEvent>
        {
            public string NodeId;
            public Vector3 Position;

            public bool Equals(ScavengeNodeDepletedEvent other) => NodeId == other.NodeId;
            public override bool Equals(object obj) => obj is ScavengeNodeDepletedEvent other && Equals(other);
            public override int GetHashCode() => NodeId?.GetHashCode() ?? 0;
        }
    }
}