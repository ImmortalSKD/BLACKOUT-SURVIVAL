using System;
using UnityEngine;

namespace Blackout.Core
{
    /// <summary>
    /// Minimal interaction contract — no Player dependency.
    /// Implementers decide what data they need (position, inventory, etc.)
    /// and fetch it via services or context at interaction time.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Returns true if the interactor can interact right now.</summary>
        bool CanInteract(Vector3 interactorPosition);

        /// <summary>Performs the interaction. Called when interactor reaches the target.</summary>
        void Interact(Vector3 interactorPosition);

        /// <summary>UI prompt shown when in range (e.g., "Search [E]").</summary>
        string InteractionPrompt { get; }
    }
}