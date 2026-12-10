using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// City That Borrows Dawn: dawn is carried from tower to tower. The beam reflects off relay
    /// mirrors; when it reaches the receiver, the next district wakes and the night gate opens.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DawnBeam : MonoBehaviour
    {
        const int MaxBounces = 6;
        const float Range = 40f;

        LineRenderer _line;
        Collider _receiver;
        Renderer _receiverRenderer;
        Transform _gate;
        Vector3 _gateClosed;
        Material _litMaterial;
        bool _solved;
        float _gateT;
        readonly List<Vector3> _points = new List<Vector3>();

        public void Init(Collider receiver, Renderer receiverRenderer, Transform gate, Material beamMaterial)
        {
            _receiver = receiver;
            _receiverRenderer = receiverRenderer;
            _gate = gate;
            _gateClosed = gate.position;
            _litMaterial = beamMaterial;
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.sharedMaterial = beamMaterial;
            _line.startWidth = 0.09f;
            _line.endWidth = 0.09f;
            _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void Update()
        {
            if (_line == null) return;
            TraceBeam();

            if (_solved && _gate != null && _gateT < 1f)
            {
                _gateT = Mathf.MoveTowards(_gateT, 1f, Time.deltaTime * 0.5f);
                _gate.position = _gateClosed + Vector3.down * (4.2f * Mathf.SmoothStep(0f, 1f, _gateT));
                if (_gateT >= 1f) _gate.gameObject.SetActive(false);
            }
        }

        void TraceBeam()
        {
            _points.Clear();
            var origin = transform.position;
            var direction = Vector3.forward;
            _points.Add(origin);

            for (int bounce = 0; bounce < MaxBounces; bounce++)
            {
                if (!Physics.Raycast(origin, direction, out RaycastHit hit, Range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    _points.Add(origin + direction * Range);
                    break;
                }
                _points.Add(hit.point);
                if (hit.collider == _receiver)
                {
                    if (!_solved) Solve();
                    break;
                }
                if (hit.collider.GetComponentInParent<LightMirror>() == null) break;
                direction = Vector3.Reflect(direction, hit.normal);
                direction.y = 0f;
                direction.Normalize();
                origin = hit.point + direction * 0.05f;
            }

            _line.positionCount = _points.Count;
            for (int i = 0; i < _points.Count; i++) _line.SetPosition(i, _points[i]);
        }

        void Solve()
        {
            _solved = true;
            if (_receiverRenderer != null) _receiverRenderer.sharedMaterial = _litMaterial;
            HUD.Narrative("Dawn is carried", "The light crosses the plaza and climbs the next tower. Somewhere ahead, a district wakes on time for the first time in a year. The night gate opens.");
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log("dawn relayed");
        }
    }
}
