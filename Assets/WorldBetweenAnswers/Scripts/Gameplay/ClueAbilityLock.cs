using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Evidence that only a particular protagonist's ability can reach: a shelf Orren must bind still,
    /// a case that opens for someone who moves like its keeper (Kest), or the one drawer of three
    /// that Iven can see is most likely to hold it.
    /// </summary>
    public sealed class ClueAbilityLock : MonoBehaviour, IAbilityTarget
    {
        Clue _clue;
        AbilityKind _kind;
        string _unlockLine;
        bool _shake;
        Vector3 _rest;
        bool _open;

        public AbilityKind Kind => _kind;
        public Vector3 TargetPosition => _rest;
        public bool IsAvailable => !_open;

        public void Init(Clue clue, AbilityKind kind, string lockedHint, string unlockLine, bool shake)
        {
            _clue = clue;
            _kind = kind;
            _unlockLine = unlockLine;
            _shake = shake;
            _rest = transform.position;
            clue.Lock(lockedHint);
        }

        void OnEnable() => AbilityTargets.Register(this);
        void OnDisable() => AbilityTargets.Unregister(this);

        public void ApplyAbility(PlayerAbilities source)
        {
            _open = true;
            transform.position = _rest;
            if (_clue != null) _clue.Unlock();
            HUD.Toast($"{source.Character.Name}: {_unlockLine}");
        }

        void Update()
        {
            if (_open || !_shake || _clue == null) return;
            transform.position = _rest + new Vector3(Mathf.Sin(Time.time * 37f), 0f, Mathf.Cos(Time.time * 29f)) * 0.015f;
        }
    }
}
