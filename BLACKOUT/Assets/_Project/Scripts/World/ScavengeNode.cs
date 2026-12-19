using System;
using UnityEngine;
using Blackout.Core;
using Blackout.Inventory;

namespace Blackout.World
{
    public sealed class ScavengeNode : MonoBehaviour, IInteractable
    {
        [Header("Scavenge Settings")]
        [SerializeField] private string _nodeId = "scavenge_node";
        [SerializeField] private int _maxInteractions = 3;
        [SerializeField] private float _interactionCooldown = 1f;
        [SerializeField] private GameObject _visualFeedback;
        [Header("Loot Settings")]
        [SerializeField] private LootTable _lootTable;

        private int _currentInteractions = 0;
        private float _lastInteractionTime = -1f;
        private IEventBus _eventBus;

        public string InteractionPrompt => $"Scavenge ({_maxInteractions - _currentInteractions} remaining)";

        private static int _nodeIdCounter = 0;

        private void Awake()
        {
            if (string.IsNullOrEmpty(_nodeId))
                _nodeId = $"scavenge_{++_nodeIdCounter}";
        }

        private void Start()
        {
            var locator = ServiceLocator.Instance;
            if (locator.TryResolve(out IEventBus bus))
                _eventBus = bus;
        }

        public bool CanInteract(Vector3 interactorPosition)
        {
            if (_currentInteractions >= _maxInteractions)
                return false;

            if (Time.time - _lastInteractionTime < _interactionCooldown)
                return false;

            return true;
        }

        public void Interact(Vector3 interactorPosition)
        {
            if (!CanInteract(interactorPosition))
                return;

            _currentInteractions++;
            _lastInteractionTime = Time.time;

            Debug.Log($"[ScavengeNode] Interacted with {_nodeId}: {_currentInteractions}/{_maxInteractions}");

            if (_visualFeedback != null)
            {
                var feedback = Instantiate(_visualFeedback, transform.position + Vector3.up, Quaternion.identity);
                Destroy(feedback, 1f);
            }

            // Grant items from loot table
            GrantLoot();

            _eventBus?.Publish(new ScavengeNodeInteractedEvent(_nodeId, _currentInteractions, _maxInteractions, transform.position));

            if (_currentInteractions >= _maxInteractions)
            {
                DepleteNode();
            }
        }

        private void GrantLoot()
        {
            if (_lootTable == null) return;

            var inventory = ServiceLocator.Instance.TryResolve(out IInventoryService inv) ? inv : null;
            if (inventory == null) return;

            var loot = _lootTable.Roll();
            if (loot.Count == 0) return;

            foreach (var (itemId, quantity) in loot)
            {
                inventory.Add(itemId, quantity, "scavenge");
                Debug.Log($"[ScavengeNode] Granting {quantity}x {itemId.Value}");
            }
        }

        private void DepleteNode()
        {
            Debug.Log($"[ScavengeNode] {_nodeId} depleted, removing");

            _eventBus?.Publish(new ScavengeNodeDepletedEvent(_nodeId, transform.position));

            Destroy(gameObject);
        }

        public readonly struct ScavengeNodeInteractedEvent : IEquatable<ScavengeNodeInteractedEvent>
        {
            public readonly string NodeId;
            public readonly int InteractionCount;
            public readonly int MaxInteractions;
            public readonly Vector3 Position;

            public ScavengeNodeInteractedEvent(string nodeId, int interactionCount, int maxInteractions, Vector3 position)
            {
                NodeId = nodeId;
                InteractionCount = interactionCount;
                MaxInteractions = maxInteractions;
                Position = position;
            }

            public bool Equals(ScavengeNodeInteractedEvent other) => NodeId == other.NodeId;
            public override bool Equals(object obj) => obj is ScavengeNodeInteractedEvent other && Equals(other);
            public override int GetHashCode() => NodeId?.GetHashCode() ?? 0;
        }

        public readonly struct ScavengeNodeDepletedEvent : IEquatable<ScavengeNodeDepletedEvent>
        {
            public readonly string NodeId;
            public readonly Vector3 Position;

            public ScavengeNodeDepletedEvent(string nodeId, Vector3 position)
            {
                NodeId = nodeId;
                Position = position;
            }

            public bool Equals(ScavengeNodeDepletedEvent other) => NodeId == other.NodeId;
            public override bool Equals(object obj) => obj is ScavengeNodeDepletedEvent other && Equals(other);
            public override int GetHashCode() => NodeId?.GetHashCode() ?? 0;
        }
    }
}