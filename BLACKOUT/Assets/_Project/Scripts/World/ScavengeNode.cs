using System;
using UnityEngine;
using Blackout.Core;
namespace Blackout.World
{
    [DefaultExecutionOrder(-100)]
    public sealed class ScavengeNode : MonoBehaviour, IInteractable
    {
        public int site;
        public string title;
        public LootTable table;
        private Session run;
        private IEventBus bus;
        public bool Home => site < 0;
        public int Remaining => Home ? 1 : run.State.industrial ?
            (Pumpworks.Done(run.State,site) ? 0 : 1) : 2 - run.State.searches[site];
        public string InteractionPrompt => Home ? title : run.State.industrial ? title+(Remaining==0?"   OK":"") : title + "   " + Remaining;
        private void Start()
        {
            run = ServiceLocator.Instance.Resolve<Session>();
            bus = ServiceLocator.Instance.Resolve<IEventBus>();
        }
        public bool CanInteract(Vector3 pos)
        {
            var d = transform.position - pos;
            return run != null && !run.Clock.IsPaused && Remaining > 0 && d.x*d.x + d.z*d.z < 6.25f;
        }
        public void Interact(Vector3 pos)
        {
            if (!CanInteract(pos)) return;
            if (run.State.industrial)
            {
                if (Home) ServiceLocator.Instance.Resolve<GameBootstrap>().CrossCanal();
                else Pumpworks.Visit(run,site);
                return;
            }
            if (Home) { run.Deposit(); return; }
            int count = 3 - Remaining;
            if (!run.Search.Collect(site,table)) return;
            bus.Publish(new ScavengeNodeInteractedEvent(title,count,2,transform.position));
            if (count == 2) bus.Publish(new ScavengeNodeDepletedEvent(title,transform.position));
        }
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
