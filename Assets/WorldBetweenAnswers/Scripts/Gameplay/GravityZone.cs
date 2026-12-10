using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Stair-Sea: an object weighs as much as it is remembered. Inside the zone, gravity is weaker.</summary>
    public sealed class GravityZone : MonoBehaviour
    {
        static readonly List<GravityZone> All = new List<GravityZone>();

        Bounds _area;
        float _scale = 1f;

        public void Configure(Bounds area, float scale)
        {
            _area = area;
            _scale = scale;
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>The gravity multiplier at a point: 1 outside every zone.</summary>
        public static float ScaleAt(Vector3 point)
        {
            foreach (var zone in All)
                if (zone._area.Contains(point)) return zone._scale;
            return 1f;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.6f, 0.8f, 1f, 0.4f);
            Gizmos.DrawWireCube(_area.center, _area.size);
        }
    }
}
