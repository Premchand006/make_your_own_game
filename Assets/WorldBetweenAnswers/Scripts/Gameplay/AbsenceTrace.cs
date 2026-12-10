using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Something that is not physically here until an ability makes it take shape.
    /// With Absence Reading (Veyra) it is a thing the Measure removed. With Echo Reconstruction
    /// (Nhal) it is a temporary echo of what used to be, and an echo can be misremembered: a
    /// non-solid trace looks real but holds nothing. Stepping stones and echoes flicker before they
    /// fade; evidence stays once found.
    /// </summary>
    public sealed class AbsenceTrace : MonoBehaviour, IAbilityTarget
    {
        public AbilityKind TraceKind = AbilityKind.AbsenceReading;
        public float Duration = 12f;
        public bool Permanent;

        bool _hideColliders = true;
        bool _solid = true;
        Clue _linkedClue;
        Renderer[] _renderers;
        Collider[] _colliders;
        bool _manifest;
        float _remaining;

        public AbilityKind Kind => TraceKind;
        public Vector3 TargetPosition => transform.position;
        public bool IsAvailable => !(Permanent && _manifest);

        void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>();
            _colliders = GetComponentsInChildren<Collider>();
            Apply(false);
        }

        void OnEnable() => AbilityTargets.Register(this);
        void OnDisable() => AbilityTargets.Unregister(this);

        /// <param name="solid">False for a misremembered echo: it can be seen but not stood on.</param>
        public void Configure(bool permanent, bool hideColliders, Clue linkedClue, bool solid = true)
        {
            Permanent = permanent;
            _hideColliders = hideColliders;
            _linkedClue = linkedClue;
            _solid = solid;
            Apply(_manifest);
        }

        public void ApplyAbility(PlayerAbilities source)
        {
            _remaining = Duration;
            Apply(true);
            if (_linkedClue != null) _linkedClue.Unlock();
        }

        void Update()
        {
            if (!_manifest || Permanent) return;
            _remaining -= Time.deltaTime;
            if (_remaining <= 0f)
            {
                Apply(false);
                return;
            }
            if (_remaining < 2.5f)
            {
                bool visible = Mathf.Repeat(Time.time * 6f, 1f) > 0.35f;
                foreach (var r in _renderers) r.enabled = visible;
            }
        }

        void Apply(bool manifest)
        {
            _manifest = manifest;
            foreach (var r in _renderers) r.enabled = manifest;
            foreach (var c in _colliders) c.enabled = (manifest && _solid) || !_hideColliders;
        }
    }
}
