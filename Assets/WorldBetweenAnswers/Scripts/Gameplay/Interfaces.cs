using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Anything the player can use with [E].</summary>
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact(PlayerInteractor interactor);
    }

    /// <summary>Anything a protagonist's ability can act on. Mythology changes what the player does, not just what they see.</summary>
    public interface IAbilityTarget
    {
        AbilityKind Kind { get; }
        Vector3 TargetPosition { get; }
        bool IsAvailable { get; }
        void ApplyAbility(PlayerAbilities source);
    }

    public static class AbilityTargets
    {
        static readonly List<IAbilityTarget> Targets = new List<IAbilityTarget>();

        public static void Register(IAbilityTarget target)
        {
            if (!Targets.Contains(target)) Targets.Add(target);
        }

        public static void Unregister(IAbilityTarget target) => Targets.Remove(target);

        /// <summary>A copy, so targets may change state while the caller iterates.</summary>
        public static List<IAbilityTarget> Snapshot() => new List<IAbilityTarget>(Targets);
    }
}
