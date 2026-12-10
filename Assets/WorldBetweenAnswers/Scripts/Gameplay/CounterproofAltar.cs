using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>The Counterproof: evidence that a single official account is not enough. Lifting it opens the choice.</summary>
    public sealed class CounterproofAltar : MonoBehaviour, IInteractable
    {
        public Transform Visual;

        static MissionRuntime Mission => MissionRuntime.Instance;

        public bool CanInteract => Mission != null && !Mission.CounterproofTaken;

        public string Prompt
        {
            get
            {
                if (Mission == null) return "";
                int missing = Mission.Plan.CluesRequired - Mission.CluesFound;
                return missing > 0
                    ? $"The Counterproof will not lift: {missing} more piece{(missing == 1 ? "" : "s")} of evidence needed"
                    : "Lift the Counterproof";
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (Mission == null) return;
            if (Mission.CluesFound < Mission.Plan.CluesRequired)
            {
                HUD.Toast(Prompt);
                return;
            }
            if (Visual != null) Visual.gameObject.SetActive(false);
            Mission.TakeCounterproof();
        }
    }
}
