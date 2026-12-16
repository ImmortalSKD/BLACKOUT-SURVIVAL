using System;
using UnityEngine;

namespace Blackout.Player
{
    public interface IPlayerController
    {
        void SetDestination(Vector3 worldPosition);
        event Action OnDestinationReached;
        Vector3 CurrentDestination { get; }
        bool IsMoving { get; }
    }
}