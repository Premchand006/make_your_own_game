using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// The protagonist's ability, which comes from who they are rather than from a skill list.
    /// Pulse abilities act on everything nearby: Absence Reading (Veyra), Echo Reconstruction (Nhal)
    /// and Probability Sight (Iven). Targeted abilities act on the one thing the protagonist faces:
    /// Binding (Orren) and Borrowed Patterns (Kest).
    /// </summary>
    public sealed class PlayerAbilities : MonoBehaviour
    {
        public float cooldown = 1.5f;
        public float pulseRadius = 15f;
        public float targetRange = 8f;
        public float observeRange = 16f;

        float _readyAt;
        bool _usedOnce;

        public CharacterDefinition Character { get; private set; }

        public void Init(CharacterDefinition character) => Character = character;

        public string StatusLine
        {
            get
            {
                if (Character == null) return "";
                float remaining = _readyAt - Time.time;
                return remaining > 0f ? $"[F] {Character.AbilityName} ({remaining:0.0}s)" : $"[F] {Character.AbilityName}";
            }
        }

        void Update()
        {
            if (Character == null || HUD.IsModal || HUD.InputConsumedThisFrame) return;
            if (!Input.GetKeyDown(KeyCode.F) || Time.time < _readyAt) return;

            _readyAt = Time.time + cooldown;
            bool worked = Character.Ability.IsPulse() ? Pulse() : Target();
            if (worked && !_usedOnce)
            {
                _usedOnce = true;
                if (MissionRuntime.Instance != null) MissionRuntime.Instance.Bark(BarkEvent.Ability);
            }
        }

        bool Pulse()
        {
            int found = 0;
            var origin = transform.position;
            foreach (var target in AbilityTargets.Snapshot())
            {
                if (target.Kind != Character.Ability || !target.IsAvailable) continue;
                if (Vector3.Distance(target.TargetPosition, origin) > pulseRadius) continue;
                target.ApplyAbility(this);
                found++;
            }

            switch (Character.Ability)
            {
                case AbilityKind.EchoReconstruction:
                    HUD.Toast(found > 0
                        ? $"Echo Reconstruction: {found} echo{(found == 1 ? "" : "es")} of what used to be here. An echo is not a complete account: check it against what is still physically here."
                        : "Echo Reconstruction: nothing here remembers being different.");
                    break;
                case AbilityKind.ProbabilitySight:
                    HUD.Toast(found > 0
                        ? $"Probability Sight: {found} outcome{(found == 1 ? "" : "s")} weighed. These are likelihoods, not promises."
                        : "Probability Sight: nothing here is uncertain enough to see.");
                    break;
                default:
                    HUD.Toast(found > 0
                        ? $"Absence Reading: {found} missing thing{(found == 1 ? "" : "s")} take shape."
                        : "Absence Reading: nothing here has been taken away.");
                    break;
            }
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"{Character.AbilityName} found {found}");
            return found > 0;
        }

        bool Target()
        {
            var origin = transform.position + Vector3.up;
            Vector3 facing;
            if (CameraDirector.Instance != null && CameraDirector.Instance.Mode != CameraMode.TwoPointFiveD)
            {
                facing = CameraDirector.Instance.transform.forward;
                facing.y = 0f;
                facing.Normalize();
            }
            else facing = GetComponent<PlayerController>().Facing;

            // Kest borrows patterns by watching, so they can reach further than Orren's touch-range vows.
            float range = Character.Ability == AbilityKind.BorrowedPatterns ? observeRange : targetRange;
            IAbilityTarget best = null;
            float bestScore = float.MaxValue;
            foreach (var target in AbilityTargets.Snapshot())
            {
                if (target.Kind != Character.Ability || !target.IsAvailable) continue;
                var toTarget = target.TargetPosition - origin;
                float distance = toTarget.magnitude;
                if (distance > range) continue;
                float alignment = distance > 0.01f ? Vector3.Dot(facing, toTarget / distance) : 1f;
                if (Character.Ability == AbilityKind.BorrowedPatterns && alignment < 0.3f && distance > 3f) continue; // must actually be watching
                float score = distance - 3f * alignment;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = target;
                }
            }

            if (best == null)
            {
                HUD.Toast(Character.Ability == AbilityKind.BorrowedPatterns
                    ? "There is nothing nearby worth imitating. Face a creature or a keeper and try again."
                    : "Nothing nearby can hold a vow.");
                return false;
            }
            best.ApplyAbility(this);
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"{Character.AbilityName} used");
            return true;
        }
    }
}
