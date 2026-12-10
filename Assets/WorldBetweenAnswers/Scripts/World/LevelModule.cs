using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// One assembled piece of the route. Every module declares which camera modes it supports, so
    /// the camera director can never force a first-person segment into a room built for third person.
    /// </summary>
    public sealed class LevelModule : MonoBehaviour
    {
        public ModuleKind Kind;
        public DomainId Domain;
        public int Index;
        public CameraMode PreferredMode = CameraMode.ThirdPerson;
        public CameraMode[] SupportedModes = { CameraMode.ThirdPerson };
        public Vector3 Entry;
        public Vector3 Exit;
        public Vector3 SafePoint;
        [TextArea] public string Summary;

        public bool Supports(CameraMode mode) => Array.IndexOf(SupportedModes, mode) >= 0;

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.9f, 1f);
            Gizmos.DrawLine(Entry + Vector3.up * 0.1f, Exit + Vector3.up * 0.1f);
            Gizmos.DrawWireSphere(SafePoint + Vector3.up * 0.5f, 0.4f);
        }
    }

    /// <summary>A jump or crossing between two walkable edges. Solutions list the abilities that can cross it instead of a jump.</summary>
    public struct Hop
    {
        public Vector3 From;
        public Vector3 To;
        public AbilityKind[] Solutions;
        public int ModuleIndex;
        public string Label;
    }

    public enum ClueSpotKind { Surface, Bell }

    public sealed class ClueSpot
    {
        public ClueSpotKind Kind;
        public Vector3 Position;
        public Transform Parent;
        public Bell Bell;
        public int ModuleIndex;
        /// <summary>
        /// Spots that share a group are mutually exclusive versions of one place (for example the
        /// two branches of an Orchard fork). The generator fills a whole group as one piece of evidence.
        /// </summary>
        public int Group = -1;
        /// <summary>Spots on structures that move or that only some routes reach: never used for ability-gated evidence.</summary>
        public bool Unstable;
    }

    /// <summary>Exactly what PlayerController can do, used by the validator to prove every route is reachable.</summary>
    public readonly struct PlayerCapabilities
    {
        public readonly float MaxGap;
        public readonly float MaxRise;
        public readonly AbilityKind Ability;

        public PlayerCapabilities(float maxGap, float maxRise, AbilityKind ability)
        {
            MaxGap = maxGap;
            MaxRise = maxRise;
            Ability = ability;
        }

        /// <summary>Derived from the controller's tuning, with a safety margin so that routes never demand a perfect jump.</summary>
        public static PlayerCapabilities For(CharacterDefinition character)
        {
            float g = -Physics.gravity.y;
            if (g <= 0f) g = 9.81f;
            float h = PlayerController.DefaultJumpHeight;
            float riseTime = Mathf.Sqrt(2f * h * g) / g;
            float fallTime = Mathf.Sqrt(2f * h / (g * PlayerController.DefaultFallMultiplier));
            float flatDistance = PlayerController.DefaultMoveSpeed * (riseTime + fallTime);
            return new PlayerCapabilities(flatDistance * 0.6f, h * 0.8f, character.Ability);
        }

        public bool CanJump(Vector3 from, Vector3 to, out string reason)
        {
            float rise = to.y - from.y;
            var planar = to - from;
            planar.y = 0f;
            float distance = planar.magnitude;
            float reach = MaxGap - Mathf.Max(0f, rise) * 0.9f;

            if (rise > MaxRise)
            {
                reason = $"rise of {rise:0.00} m is above the jump height ({MaxRise:0.00} m)";
                return false;
            }
            if (distance > reach)
            {
                reason = $"gap of {distance:0.00} m is beyond jump reach ({reach:0.00} m at this rise)";
                return false;
            }
            reason = null;
            return true;
        }
    }
}
