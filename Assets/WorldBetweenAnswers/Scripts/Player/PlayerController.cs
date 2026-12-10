using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Rigidbody character controller for third-person, first-person and 2.5D play.
    /// Movement is camera-relative (the CameraDirector supplies the basis). Velocity is shaped
    /// directly rather than through forces, which keeps it responsive and predictable. It handles
    /// coyote time, jump buffering, slopes, a lane lock for 2.5D sections, riding moving
    /// platforms, gravity zones, and Kest's borrowed movement patterns.
    /// The route validator derives its jump limits from the Default* constants below, so if you
    /// retune them the generator's reachability checks follow automatically.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class PlayerController : MonoBehaviour
    {
        public const float DefaultMoveSpeed = 6f;
        public const float DefaultJumpHeight = 1.5f;
        public const float DefaultFallMultiplier = 1.8f;

        [Header("Movement")]
        public float moveSpeed = DefaultMoveSpeed;
        public float groundAcceleration = 60f;
        public float airAcceleration = 20f;
        [Range(0f, 89f)] public float maxSlopeAngle = 50f;
        public float turnSpeed = 12f;

        [Header("Jump")]
        public float jumpHeight = DefaultJumpHeight;
        public float fallGravityMultiplier = DefaultFallMultiplier;
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.15f;

        [Header("Ground probe")]
        public float groundProbeDistance = 0.3f;

        public bool IsGrounded { get; private set; }
        public Vector3 Facing => _visualRoot != null ? _visualRoot.forward : transform.forward;

        /// <summary>The borrowed movement pattern, if any, and how long it lasts.</summary>
        public string PatternStatus => _patternUntil > Time.time ? $"Borrowed: {_patternName} ({_patternUntil - Time.time:0}s)" : null;

        Rigidbody _body;
        CapsuleCollider _capsule;
        Transform _visualRoot;
        Renderer[] _visualRenderers;
        Vector2 _moveInput;
        Vector3 _groundNormal = Vector3.up;
        MovingPlatform _platform;
        float _lastGroundedTime = -10f;
        float _lastJumpPressedTime = -10f;
        float _lastJumpTime = -10f;
        bool _laneLocked;
        float _laneX;

        string _patternName;
        float _patternUntil;
        float _patternJumpMultiplier = 1f;
        int _patternAirJumps;
        int _airJumpsLeft;

        void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _capsule = GetComponent<CapsuleCollider>();

            _body.mass = 70f;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.Continuous;
            _body.constraints = RigidbodyConstraints.FreezeRotation;

            _capsule.height = 1.8f;
            _capsule.radius = 0.35f;
            _capsule.center = new Vector3(0f, 0.9f, 0f);
            RigidbodyCompat.MakeFrictionless(_capsule);
        }

        public void SetVisualRoot(Transform root)
        {
            _visualRoot = root;
            _visualRenderers = root.GetComponentsInChildren<Renderer>();
        }

        public void SetVisualHidden(bool hidden)
        {
            if (_visualRenderers == null) return;
            foreach (var r in _visualRenderers)
                if (r != null) r.enabled = !hidden;
        }

        /// <summary>In 2.5D the player is held on a lane at a fixed X and moves along Z.</summary>
        public void SetLane(bool locked, float x)
        {
            _laneLocked = locked;
            _laneX = x;
        }

        public void Teleport(Vector3 feet)
        {
            _body.position = feet;
            transform.position = feet;
            _body.SetVelocity(Vector3.zero);
        }

        public void Knockback(Vector3 velocity)
        {
            _body.SetVelocity(velocity);
            _lastJumpTime = Time.time;
        }

        /// <summary>Kest's Borrowed Patterns: move like the observed creature for a while.</summary>
        public void ApplyPattern(string patternName, float jumpMultiplier, int airJumps, float duration)
        {
            _patternName = patternName;
            _patternJumpMultiplier = jumpMultiplier;
            _patternAirJumps = airJumps;
            _airJumpsLeft = airJumps;
            _patternUntil = Time.time + duration;
        }

        bool PatternActive => _patternUntil > Time.time;

        void Update()
        {
            bool acceptInput = !HUD.IsModal && !HUD.InputConsumedThisFrame;
            if (acceptInput)
            {
                _moveInput = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
                if (Input.GetKeyDown(KeyCode.Space)) _lastJumpPressedTime = Time.time;
            }
            else
            {
                _moveInput = Vector2.zero;
            }
            UpdateFacing();
        }

        void FixedUpdate()
        {
            float now = Time.time;
            ProbeGround(now);

            float gravityScale = GravityZone.ScaleAt(_body.position + Vector3.up);
            float gravity = -Physics.gravity.y * gravityScale;

            CameraDirector.GetMoveBasis(out var forward, out var right);
            Vector3 wish = _laneLocked ? right * _moveInput.x : right * _moveInput.x + forward * _moveInput.y;
            if (wish.sqrMagnitude > 1f) wish.Normalize();

            // Move relative to whatever we stand on, so drifting islands carry the player.
            Vector3 carrier = IsGrounded && _platform != null ? _platform.Velocity : Vector3.zero;
            carrier.y = 0f;

            Vector3 velocity = _body.GetVelocity();
            var planar = new Vector3(velocity.x, 0f, velocity.z) - carrier;
            float acceleration = IsGrounded ? groundAcceleration : airAcceleration;
            Vector3 change = Vector3.MoveTowards(planar, wish * moveSpeed, acceleration * Time.fixedDeltaTime) - planar;
            if (IsGrounded) change = Vector3.ProjectOnPlane(change, _groundNormal);
            velocity += change; // the target is relative to the carrier, so the player converges on platform speed plus input

            if (_laneLocked) velocity.x = (_laneX - _body.position.x) * 12f;

            bool jumpBuffered = now - _lastJumpPressedTime <= jumpBufferTime;
            bool withinCoyote = now - _lastGroundedTime <= coyoteTime;
            float height = jumpHeight * (PatternActive ? _patternJumpMultiplier : 1f);
            if (jumpBuffered && withinCoyote)
            {
                velocity.y = Mathf.Sqrt(2f * gravity * height);
                ConsumeJump(now);
            }
            else if (jumpBuffered && !IsGrounded && PatternActive && _airJumpsLeft > 0 && now - _lastJumpTime > 0.2f)
            {
                velocity.y = Mathf.Sqrt(2f * gravity * jumpHeight);
                _airJumpsLeft--;
                ConsumeJump(now);
            }

            _body.SetVelocity(velocity);

            if (IsGrounded)
                _body.AddForce(-Vector3.ProjectOnPlane(Physics.gravity, _groundNormal), ForceMode.Acceleration); // no sliding on slopes
            else
            {
                float extra = (velocity.y < 0f ? fallGravityMultiplier : 1f) * gravityScale - 1f;
                _body.AddForce(Physics.gravity * extra, ForceMode.Acceleration);                                // snappier falls, lighter gravity zones
            }
        }

        void ConsumeJump(float now)
        {
            _lastJumpPressedTime = -10f;
            _lastGroundedTime = -10f;
            _lastJumpTime = now;
            IsGrounded = false;
        }

        void ProbeGround(float now)
        {
            IsGrounded = false;
            _groundNormal = Vector3.up;
            _platform = null;
            if (now - _lastJumpTime < 0.15f) return;

            float radius = _capsule.radius * 0.9f;
            Vector3 origin = _body.position + Vector3.up * (_capsule.radius + 0.05f);
            if (Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit, groundProbeDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && Vector3.Angle(hit.normal, Vector3.up) <= maxSlopeAngle)
            {
                IsGrounded = true;
                _groundNormal = hit.normal;
                _lastGroundedTime = now;
                _airJumpsLeft = _patternAirJumps;
                if (hit.rigidbody != null) _platform = hit.rigidbody.GetComponent<MovingPlatform>();
            }
        }

        void UpdateFacing()
        {
            if (_visualRoot == null) return;
            Quaternion target;
            var director = CameraDirector.Instance;
            if (director != null && director.Mode == CameraMode.FirstPerson)
            {
                target = Quaternion.Euler(0f, director.Yaw, 0f);
            }
            else
            {
                var planar = _body.GetVelocity();
                planar.y = 0f;
                if (_laneLocked) planar.x = 0f;
                if (planar.sqrMagnitude < 0.25f) return;
                target = Quaternion.LookRotation(planar.normalized, Vector3.up);
            }
            _visualRoot.rotation = Quaternion.Slerp(_visualRoot.rotation, target, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
        }
    }
}
