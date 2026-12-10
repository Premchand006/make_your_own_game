using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Salt Archive: the tide rises over the causeway and falls again. Anyone caught on the causeway
    /// at high tide is swept back to the last checkpoint. The salt refuges stay above the water.
    /// </summary>
    public sealed class TideWater : MonoBehaviour
    {
        /// <summary>Shown on the HUD while the player is on a tidal causeway.</summary>
        public static string Status { get; private set; }

        float _lowTop;
        float _highTop;
        float _period;
        float _phase;
        Bounds _causeway;
        bool _playerInside;

        public float SurfaceY { get; private set; }

        public void Init(float lowTop, float highTop, float period, float phase, Bounds causeway)
        {
            _lowTop = lowTop;
            _highTop = highTop;
            _period = period;
            _phase = phase;
            _causeway = causeway;
            Apply();
        }

        void OnDisable()
        {
            if (_playerInside) Status = null;
        }

        void Update()
        {
            Apply();
            var game = GameBootstrap.Instance;
            var player = game != null ? game.Player : null;
            if (player == null) return;

            var feet = player.transform.position;
            bool inside = _causeway.Contains(new Vector3(feet.x, _causeway.center.y, feet.z));
            if (inside != _playerInside)
            {
                _playerInside = inside;
                if (!inside) Status = null;
            }
            if (!inside) return;

            float rising = Mathf.Cos(Phase01() * Mathf.PI * 2f);
            Status = rising > 0f ? "Tide: rising. Get to a salt refuge." : "Tide: falling. Cross while you can.";

            if (feet.y < SurfaceY - 0.4f)
            {
                game.Respawn("The tide takes you back to where you started remembering.");
                if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log("swept by the tide");
            }
        }

        float Phase01() => Mathf.Repeat((Time.time + _phase) / _period, 1f);

        void Apply()
        {
            float wave = Mathf.Sin(Phase01() * Mathf.PI * 2f) * 0.5f + 0.5f;
            SurfaceY = Mathf.Lerp(_lowTop, _highTop, wave);
            var p = transform.position;
            transform.position = new Vector3(p.x, SurfaceY - transform.localScale.y * 0.5f, p.z);
        }
    }
}
