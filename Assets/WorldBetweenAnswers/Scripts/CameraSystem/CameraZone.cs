using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A volume that asks the camera director for a perspective. It is polled by position rather
    /// than through trigger callbacks, so a respawn or teleport can never leave a mode stuck.
    /// </summary>
    public sealed class CameraZone : MonoBehaviour
    {
        public static readonly List<CameraZone> All = new List<CameraZone>();

        public CameraMode Mode;
        public Bounds Area;
        public float LaneX;
        public LevelModule Module;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void OnDrawGizmos()
        {
            Gizmos.color = Mode == CameraMode.FirstPerson ? new Color(1f, 0.8f, 0.2f) : new Color(0.8f, 0.4f, 1f);
            Gizmos.DrawWireCube(Area.center, Area.size);
        }
    }
}
