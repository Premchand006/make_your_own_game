using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Every expedition begins at a door that should not exist. Looking back through it reopens the briefing.</summary>
    public sealed class ImpossibleDoor : MonoBehaviour, IInteractable
    {
        public string Prompt => "Look back through the impossible door (briefing)";
        public bool CanInteract => true;

        public void Interact(PlayerInteractor interactor)
        {
            if (HUD.Instance != null) HUD.Instance.ShowBriefing();
        }
    }
}
