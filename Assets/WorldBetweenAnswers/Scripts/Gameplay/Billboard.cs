using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Keeps world-space labels turned toward the camera.</summary>
    public sealed class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null) return;
            transform.rotation = Quaternion.LookRotation(transform.position - camera.transform.position, Vector3.up);
        }
    }
}
