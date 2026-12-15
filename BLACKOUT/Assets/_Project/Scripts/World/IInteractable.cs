using Blackout.Player;

namespace Blackout.World
{
    public interface IInteractable
    {
        void Interact(IPlayerController player);
        bool CanInteract(IPlayerController player);
        string InteractionPrompt { get; }
    }
}