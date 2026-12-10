using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A tile that may or may not hold your weight. Iven's Probability Sight shows how likely each
    /// tile is to hold, but a likelihood is not a certainty: one tile that looks dangerous holds anyway.
    /// Tiles that give way fall, then return a few seconds later.
    /// </summary>
    public sealed class ProbabilityTile : MonoBehaviour, IAbilityTarget
    {
        const float FallDelay = 0.35f, ResetTime = 4f;

        bool _holds;
        float _probability;
        bool _revealed;
        Renderer _renderer;
        Collider _collider;
        Vector3 _rest;
        float _fallTimer = -1f;
        float _downTime;

        public AbilityKind Kind => AbilityKind.ProbabilitySight;
        public Vector3 TargetPosition => transform.position;
        public bool IsAvailable => !_revealed;

        public void Init(bool holds, float probability)
        {
            _holds = holds;
            _probability = probability;
            _renderer = GetComponent<Renderer>();
            _collider = GetComponent<Collider>();
            _rest = transform.position;
        }

        void OnEnable() => AbilityTargets.Register(this);
        void OnDisable() => AbilityTargets.Unregister(this);

        public void ApplyAbility(PlayerAbilities source)
        {
            _revealed = true;
            var color = Color.Lerp(new Color(0.85f, 0.25f, 0.2f), new Color(0.3f, 0.85f, 0.45f), _probability);
            if (_renderer != null) _renderer.material.color = color;
            Geo.Label(transform.parent, _rest + Vector3.up * 0.6f, $"{Mathf.RoundToInt(_probability * 100f)}%", color, 0.06f);
        }

        void Update()
        {
            if (_holds) return;

            if (_downTime > 0f)
            {
                _downTime -= Time.deltaTime;
                transform.position += Vector3.down * (9f * Time.deltaTime);
                if (_downTime <= 0f)
                {
                    transform.position = _rest;
                    if (_collider != null) _collider.enabled = true;
                    if (_renderer != null) _renderer.enabled = true;
                }
                return;
            }

            if (_fallTimer >= 0f)
            {
                _fallTimer -= Time.deltaTime;
                transform.position = _rest + new Vector3(Mathf.Sin(Time.time * 60f) * 0.03f, 0f, 0f);
                if (_fallTimer < 0f)
                {
                    if (_collider != null) _collider.enabled = false;
                    _downTime = ResetTime;
                    _fallTimer = -1f;
                }
                return;
            }

            var player = GameBootstrap.Instance != null ? GameBootstrap.Instance.Player : null;
            if (player == null || !player.IsGrounded) return;
            var feet = player.transform.position;
            float topY = _rest.y + 0.15f;
            if (Mathf.Abs(feet.x - _rest.x) < 0.9f && Mathf.Abs(feet.z - _rest.z) < 0.9f && feet.y > topY - 0.2f && feet.y < topY + 0.4f)
                _fallTimer = FallDelay;
        }
    }
}
