using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A kinematic platform that drifts back and forth. The player controller adds the platform's
    /// velocity while standing on it, so riding one feels natural.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class MovingPlatform : MonoBehaviour
    {
        Rigidbody _body;
        Vector3 _origin;
        Vector3 _axis = Vector3.right;
        float _amplitude = 2f;
        float _period = 6f;
        float _phase;

        public Vector3 Velocity { get; private set; }

        void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
        }

        public void Configure(Vector3 origin, Vector3 axis, float amplitude, float period, float phase)
        {
            _origin = origin;
            _axis = axis.normalized;
            _amplitude = amplitude;
            _period = Mathf.Max(0.5f, period);
            _phase = phase;
            transform.position = Evaluate(Time.time);
        }

        Vector3 Evaluate(float time) => _origin + _axis * (_amplitude * Mathf.Sin(time * Mathf.PI * 2f / _period + _phase));

        void FixedUpdate()
        {
            var next = Evaluate(Time.time);
            Velocity = (next - _body.position) / Time.fixedDeltaTime;
            _body.MovePosition(next);
        }
    }
}
