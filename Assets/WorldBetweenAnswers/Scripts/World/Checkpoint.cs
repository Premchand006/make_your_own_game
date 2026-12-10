using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Respawn point for a module. Polled by position, so it does not depend on trigger callbacks.</summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        public static readonly List<Checkpoint> All = new List<Checkpoint>();

        public Bounds Area;
        public Vector3 SafePoint;
        public LevelModule Module;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 1f, 0.4f, 0.4f);
            Gizmos.DrawWireCube(Area.center, Area.size);
        }
    }
}
