using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A creature that crosses an impassable stretch every day. Kest can watch it and borrow its
    /// movement pattern (higher jumps and one extra leap in mid-air) for a limited time.
    /// </summary>
    public sealed class PatternCreature : MonoBehaviour, IAbilityTarget
    {
        Vector3[] _path;
        string _patternName;
        float _jumpMultiplier;
        int _airJumps;
        float _duration;
        Transform _body;
        int _index;
        int _direction = 1;
        float _t;
        const float HopTime = 0.85f, Pause = 0.5f, ArcHeight = 1.4f;

        public AbilityKind Kind => AbilityKind.BorrowedPatterns;
        public Vector3 TargetPosition => _body != null ? _body.position : transform.position;
        public bool IsAvailable => true;

        public void Init(Vector3[] path, string patternName, float jumpMultiplier, int airJumps, float duration, Material skin, Material fins)
        {
            _path = path;
            _patternName = patternName;
            _jumpMultiplier = jumpMultiplier;
            _airJumps = airJumps;
            _duration = duration;

            _body = Geo.Sphere(transform, "Skimmer Body", path[0] + Vector3.up * 0.35f, 0.6f, skin).transform;
            foreach (float side in new[] { -1f, 1f })
            {
                var fin = Geo.Box(_body, "Fin", _body.position + new Vector3(side * 0.45f, 0.05f, -0.1f), new Vector3(0.5f, 0.05f, 0.3f), fins, collider: false);
                fin.transform.localScale = new Vector3(0.8f, 0.08f, 0.5f);
            }
        }

        void OnEnable() => AbilityTargets.Register(this);
        void OnDisable() => AbilityTargets.Unregister(this);

        public void ApplyAbility(PlayerAbilities source)
        {
            var controller = source.GetComponent<PlayerController>();
            if (controller == null) return;
            controller.ApplyPattern(_patternName, _jumpMultiplier, _airJumps, _duration);
            HUD.Narrative($"{source.Character.Name} borrows {_patternName}",
                "Watch how it gathers before it leaps, and how it kicks once more in the air. For a little while, that is how you move too. Jump higher, and press Space again in mid-air.");
        }

        void Update()
        {
            if (_path == null || _body == null) return;
            _t += Time.deltaTime;
            int next = _index + _direction;
            if (next < 0 || next >= _path.Length)
            {
                _direction = -_direction;
                next = _index + _direction;
            }

            float hop = Mathf.Clamp01((_t - Pause) / HopTime);
            var from = _path[_index];
            var to = _path[next];
            var position = Vector3.Lerp(from, to, hop) + Vector3.up * (0.35f + Mathf.Sin(hop * Mathf.PI) * ArcHeight);
            var heading = to - from;
            heading.y = 0f;
            if (heading.sqrMagnitude > 0.01f) _body.rotation = Quaternion.LookRotation(heading, Vector3.up);
            _body.position = position;

            if (_t >= Pause + HopTime)
            {
                _t = 0f;
                _index = next;
            }
        }
    }
}
