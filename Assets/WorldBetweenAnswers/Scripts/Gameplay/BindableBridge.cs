using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A collapsed path that Orren can hold in place with a conditional vow. While the condition
    /// holds, the planks rise and lock. Break the condition and the binding fails. Reach the far
    /// side and the vow is kept: the path stays whole for good.
    /// </summary>
    public sealed class BindableBridge : MonoBehaviour, IAbilityTarget
    {
        public enum VowCondition { NoTurningBack, BeforeTheCountOfTwelve }

        /// <summary>Shown on the HUD while a vow is active.</summary>
        public static string ActiveVowStatus { get; private set; }

        public VowCondition Condition;
        public float StartZ;
        public float EndZ;
        public Vector3 Anchor;
        public float RaiseSpeed = 1.4f;

        readonly List<Transform> _planks = new List<Transform>();
        readonly List<Pose> _bound = new List<Pose>();
        readonly List<Pose> _fallen = new List<Pose>();
        float _blend;
        float _appliedBlend = -1f;
        float _furthestZ;
        float _countdown;

        public bool IsBound { get; private set; }
        public bool IsKept { get; private set; }

        public AbilityKind Kind => AbilityKind.Binding;
        public Vector3 TargetPosition => Anchor;
        public bool IsAvailable => !IsBound && !IsKept;

        public string VowText => Condition == VowCondition.NoTurningBack
            ? "\"Hold until I reach the far side. I will not turn back.\""
            : "\"Hold while I count to twelve. I will be across before I finish.\"";

        public void Configure(VowCondition condition, float startZ, float endZ, Vector3 anchor)
        {
            Condition = condition;
            StartZ = startZ;
            EndZ = endZ;
            Anchor = anchor;
        }

        public void AddPlank(Transform plank, Pose bound, Pose fallen)
        {
            _planks.Add(plank);
            _bound.Add(bound);
            _fallen.Add(fallen);
        }

        void OnEnable() => AbilityTargets.Register(this);

        void OnDisable()
        {
            AbilityTargets.Unregister(this);
            if (IsBound) ActiveVowStatus = null;
        }

        public void ApplyAbility(PlayerAbilities source)
        {
            IsBound = true;
            _furthestZ = source.transform.position.z;
            _countdown = 12f;
            HUD.Narrative($"{source.Character.Name} binds the broken path",
                VowText + "\n\nThe planks rise and lock into place. If the condition is broken, the binding fails.");
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"vow made: {Condition}");
        }

        void Update()
        {
            _blend = Mathf.MoveTowards(_blend, IsBound || IsKept ? 1f : 0f, Time.deltaTime * RaiseSpeed);
            if (!Mathf.Approximately(_blend, _appliedBlend))
            {
                _appliedBlend = _blend;
                float t = Mathf.SmoothStep(0f, 1f, _blend);
                for (int i = 0; i < _planks.Count; i++)
                    _planks[i].SetPositionAndRotation(
                        Vector3.Lerp(_fallen[i].position, _bound[i].position, t),
                        Quaternion.Slerp(_fallen[i].rotation, _bound[i].rotation, t));
            }

            if (!IsBound) return;
            var player = GameBootstrap.Instance != null ? GameBootstrap.Instance.Player : null;
            if (player == null) return;
            var p = player.transform.position;
            _furthestZ = Mathf.Max(_furthestZ, p.z);

            if (Condition == VowCondition.NoTurningBack)
            {
                ActiveVowStatus = "Vow: do not turn back";
                if (p.z > StartZ - 0.5f && p.z < _furthestZ - 1.5f)
                {
                    Break("You turned back. The vow did not hold.");
                    return;
                }
            }
            else
            {
                _countdown -= Time.deltaTime;
                ActiveVowStatus = $"Vow: across before twelve ({Mathf.CeilToInt(Mathf.Max(0f, 12f - _countdown))}/12)";
                if (_countdown <= 0f)
                {
                    if (p.z >= EndZ) Keep();
                    else Break("The count ran out before you were across.");
                    return;
                }
            }

            if (p.y < Anchor.y - 4f)
            {
                Break("You fell. The vow had nothing left to hold.");
                return;
            }
            if (p.z >= EndZ + 0.75f && p.y > Anchor.y - 2.5f) Keep();
        }

        void Keep()
        {
            IsBound = false;
            IsKept = true;
            ActiveVowStatus = null;
            HUD.Narrative("The vow is kept", "The path remembers being whole. It will hold now for anyone who crosses.");
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log("vow kept");
        }

        void Break(string reason)
        {
            IsBound = false;
            ActiveVowStatus = null;
            HUD.Toast(reason + " Bind it again [F].");
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log("vow broken: " + reason);
        }
    }
}
