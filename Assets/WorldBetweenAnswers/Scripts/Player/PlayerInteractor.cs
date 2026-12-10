using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Finds the interactable the player means and handles [E]. In first person it uses the
    /// camera's aim. Otherwise it picks the nearest interactable, favouring those in front.
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        public float reach = 2.4f;
        public float firstPersonReach = 3.5f;

        readonly Collider[] _buffer = new Collider[32];
        PlayerController _controller;

        public IInteractable Current { get; private set; }

        void Awake() => _controller = GetComponent<PlayerController>();

        void Update()
        {
            if (HUD.IsModal)
            {
                Current = null;
                return;
            }

            Current = Find();
            if (Current != null && !HUD.InputConsumedThisFrame && Input.GetKeyDown(KeyCode.E))
                Current.Interact(this);
        }

        IInteractable Find()
        {
            var director = CameraDirector.Instance;
            if (director != null && director.Mode == CameraMode.FirstPerson)
            {
                var ray = new Ray(director.transform.position, director.transform.forward);
                if (Physics.Raycast(ray, out RaycastHit hit, firstPersonReach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
                {
                    var aimed = hit.collider.GetComponentInParent<IInteractable>();
                    if (aimed != null && aimed.CanInteract) return aimed;
                }
            }

            var chest = transform.position + Vector3.up;
            var facing = _controller != null ? _controller.Facing : transform.forward;
            int count = Physics.OverlapSphereNonAlloc(chest, reach, _buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            IInteractable best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                var candidate = _buffer[i].GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract) continue;
                var toward = _buffer[i].ClosestPoint(chest) - chest;
                float distance = toward.magnitude;
                toward.y = 0f;
                float alignment = toward.sqrMagnitude > 0.0001f ? Vector3.Dot(facing, toward.normalized) : 1f;
                float score = distance - 0.6f * alignment;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }
            return best;
        }
    }
}
