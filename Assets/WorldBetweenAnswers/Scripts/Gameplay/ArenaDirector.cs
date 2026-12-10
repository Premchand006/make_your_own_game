using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Act V: the reckoning with the Measure. The player sets a Counterproof from each changed domain
    /// into its socket while the Quiet presses outward in rings that must be jumped. Every
    /// contradiction set down slows the Measure. When all are placed, it has to listen.
    /// </summary>
    public sealed class ArenaDirector : MonoBehaviour
    {
        sealed class Wave
        {
            public float Radius;
            public Transform[] Segments;
        }

        const int SegmentsPerWave = 44;
        const float WaveHeight = 0.55f;

        readonly List<CounterproofSocket> _sockets = new List<CounterproofSocket>();
        readonly List<Wave> _waves = new List<Wave>();
        Vector3 _center;
        float _radius;
        Material _quiet;
        Transform _halo;
        bool _begun;
        bool _reckoning;
        float _nextWave;
        float _hitCooldown;

        public int SocketCount => _sockets.Count;
        public int Filled { get; private set; }
        public bool Begun => _begun;
        public bool Reckoning => _reckoning;

        public void Init(Vector3 center, float radius, Material quiet, Transform halo)
        {
            _center = center;
            _radius = radius;
            _quiet = quiet;
            _halo = halo;
        }

        public void AddSocket(CounterproofSocket socket) => _sockets.Add(socket);

        public void OnSocketFilled(CounterproofSocket socket)
        {
            Filled++;
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"counterproof set down: {socket.Domain.Name}");
            if (Filled < _sockets.Count)
            {
                HUD.Toast($"The Measure's halo falters. {_sockets.Count - Filled} more to go.");
                return;
            }

            _reckoning = true;
            foreach (var wave in _waves) DestroyWave(wave);
            _waves.Clear();
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.BeginReckoning(Filled);
        }

        void Update()
        {
            if (_halo != null) _halo.Rotate(0f, (_reckoning ? 4f : 24f - 4f * Filled) * Time.deltaTime, 0f, Space.World);
            if (HUD.IsModal || _reckoning) return;

            var player = GameBootstrap.Instance != null ? GameBootstrap.Instance.Player : null;
            if (player == null) return;
            var feet = player.transform.position;
            var offset = feet - _center;
            offset.y = 0f;

            if (!_begun)
            {
                if (offset.magnitude > _radius) return;
                _begun = true;
                _nextWave = Time.time + 3f;
                if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log("entered the Measure's arena");
                if (HUD.Instance != null) HUD.Instance.ShowDialogue(CharacterVoices.MeasureOpening(), null);
                return;
            }

            // Each contradiction set down makes the Quiet slower and less frequent.
            float interval = 4f + 1.3f * Filled;
            float speed = Mathf.Max(2.5f, 6f - 1.1f * Filled);
            if (Time.time >= _nextWave)
            {
                _waves.Add(SpawnWave());
                _nextWave = Time.time + interval;
            }

            _hitCooldown -= Time.deltaTime;
            float distance = offset.magnitude;
            for (int i = _waves.Count - 1; i >= 0; i--)
            {
                var wave = _waves[i];
                wave.Radius += speed * Time.deltaTime;
                if (wave.Radius > _radius + 2f)
                {
                    DestroyWave(wave);
                    _waves.RemoveAt(i);
                    continue;
                }
                PlaceWave(wave);

                bool onRing = Mathf.Abs(distance - wave.Radius) < 0.45f;
                bool low = feet.y < _center.y + WaveHeight - 0.05f;
                if (onRing && low && _hitCooldown <= 0f)
                {
                    _hitCooldown = 1f;
                    var outward = distance > 0.01f ? offset / distance : Vector3.forward;
                    player.Knockback(outward * 7f + Vector3.up * 4f);
                    HUD.Toast("The Quiet presses one account into you. Hold on to yours. Jump the rings.");
                }
            }
        }

        Wave SpawnWave()
        {
            var wave = new Wave { Radius = 2f, Segments = new Transform[SegmentsPerWave] };
            for (int i = 0; i < SegmentsPerWave; i++)
                wave.Segments[i] = Geo.Box(transform, "Quiet Wave", _center, new Vector3(0.5f, WaveHeight, 0.25f), _quiet, collider: false).transform;
            PlaceWave(wave);
            return wave;
        }

        void PlaceWave(Wave wave)
        {
            float arc = wave.Radius * 2f * Mathf.PI / SegmentsPerWave;
            for (int i = 0; i < SegmentsPerWave; i++)
            {
                float angle = i * 360f / SegmentsPerWave;
                var rotation = Quaternion.Euler(0f, angle, 0f);
                var segment = wave.Segments[i];
                segment.SetPositionAndRotation(_center + rotation * Vector3.forward * wave.Radius + Vector3.up * (WaveHeight * 0.5f), rotation * Quaternion.Euler(0f, 90f, 0f));
                segment.localScale = new Vector3(Mathf.Max(0.3f, arc * 0.8f), WaveHeight, 0.25f);
            }
        }

        static void DestroyWave(Wave wave)
        {
            foreach (var segment in wave.Segments)
                if (segment != null) Destroy(segment.gameObject);
        }
    }
}
