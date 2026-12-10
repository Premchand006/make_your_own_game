using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// The companion walks with the protagonist and speaks at key moments. They have no collider
    /// and cannot be lost: if they fall too far behind or the route has no ground under them, they
    /// catch up.
    /// </summary>
    public sealed class CompanionFollower : MonoBehaviour
    {
        const float FollowDistance = 2.4f, Speed = 6.5f, CatchUpDistance = 14f;

        PlayerController _target;
        bool[] _spoken;
        float _nextBarkTime;

        public CharacterDefinition Character { get; private set; }

        public static CompanionFollower Spawn(CharacterDefinition character, PlayerController target, MaterialPalette palette)
        {
            const int ignoreRaycastLayer = 2;
            var go = new GameObject($"{character.Name} (companion)") { layer = ignoreRaycastLayer };
            go.transform.position = target.transform.position - target.Facing * 2f;
            var body = palette.Make(character.Color, 0.2f);
            var trim = palette.Make(character.TrimColor, 0.5f);
            AddPart(go.transform, PrimitiveType.Capsule, new Vector3(0f, 0.9f, 0f), new Vector3(0.65f, 0.88f, 0.65f), body);
            AddPart(go.transform, PrimitiveType.Cube, new Vector3(0f, 1.48f, 0.26f), new Vector3(0.42f, 0.11f, 0.11f), trim);

            var follower = go.AddComponent<CompanionFollower>();
            follower.Character = character;
            follower._target = target;
            follower._spoken = new bool[System.Enum.GetValues(typeof(BarkEvent)).Length];
            return follower;
        }

        static void AddPart(Transform parent, PrimitiveType type, Vector3 localPosition, Vector3 scale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.layer = parent.gameObject.layer;
            Geo.RemoveCollider(part);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        /// <summary>Speak a line for this moment. Most moments are voiced once per expedition.</summary>
        public void Say(BarkEvent moment, bool repeatable = false)
        {
            int i = (int)moment;
            if (!repeatable && _spoken[i]) return;
            if (repeatable && Time.time < _nextBarkTime) return;
            _spoken[i] = true;
            _nextBarkTime = Time.time + 8f;
            HUD.Toast($"{Character.Name}: \"{CharacterVoices.Bark(Character.Id, moment)}\"");
        }

        void Update()
        {
            if (_target == null) return;
            var position = transform.position;
            var targetPos = _target.transform.position;
            var desired = targetPos - _target.Facing * FollowDistance + Vector3.Cross(Vector3.up, _target.Facing) * 0.9f;

            float distance = Vector3.Distance(position, targetPos);
            if (distance > CatchUpDistance)
            {
                transform.position = targetPos - _target.Facing * 1.5f;
                return;
            }

            var toDesired = desired - position;
            toDesired.y = 0f;
            if (toDesired.magnitude > 0.4f && distance > FollowDistance * 0.8f)
            {
                var step = Vector3.ClampMagnitude(toDesired, Speed * Time.deltaTime * Mathf.Clamp01(toDesired.magnitude));
                var next = position + step;
                // Only walk where there is ground; otherwise wait for the protagonist to make room.
                if (Physics.Raycast(next + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 6f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    next.y = Mathf.Lerp(position.y, hit.point.y, 0.5f);
                    transform.position = next;
                }
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toDesired.normalized, Vector3.up), 8f * Time.deltaTime);
            }
            else
            {
                var look = targetPos - position;
                look.y = 0f;
                if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look, Vector3.up), 4f * Time.deltaTime);
            }

            // Ground that drops away beneath a waiting companion (a pruned branch, a tile) is not their problem.
            if (!Physics.Raycast(transform.position + Vector3.up, Vector3.down, 4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && _target.IsGrounded)
                transform.position = targetPos - _target.Facing * 1.5f;
        }
    }
}
