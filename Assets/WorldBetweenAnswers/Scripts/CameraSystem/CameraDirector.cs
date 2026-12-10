using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Owns the three camera perspectives and changes them only at deliberate transitions: camera
    /// zones, or a manual toggle where the current module supports it. It never forces a mode into
    /// a module that does not declare support for it.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraDirector : MonoBehaviour
    {
        public static CameraDirector Instance { get; private set; }

        [Header("Third person")]
        public float distance = 5.2f;
        public float pivotHeight = 1.6f;
        public float collisionRadius = 0.25f;

        [Header("First person")]
        public float eyeHeight = 1.6f;

        [Header("2.5D")]
        public float sideDistance = 13f;
        public float sideHeight = 2.2f;
        public float sideLead = 2f;

        public CameraMode Mode { get; private set; } = CameraMode.ThirdPerson;
        public CameraZone ActiveZone { get; private set; }
        public LevelModule CurrentModule { get; set; }
        public float Yaw => _yaw;

        PlayerController _player;
        float _yaw;
        float _pitch = 14f;
        float _laneX;
        float _transition;
        CameraMode? _manualMode;
        readonly HashSet<CameraZone> _warned = new HashSet<CameraZone>();

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Init(PlayerController player)
        {
            _player = player;
            _yaw = 0f;
            _pitch = 14f;
            _manualMode = null;
            ActiveZone = null;
            CurrentModule = null;
            Mode = CameraMode.ThirdPerson;
            ApplyModeToPlayer();
            ComputePose(out var position, out var rotation);
            transform.SetPositionAndRotation(position, rotation);
        }

        /// <summary>The directions that "forward" and "right" input map to for the current perspective.</summary>
        public static void GetMoveBasis(out Vector3 forward, out Vector3 right)
        {
            var director = Instance;
            if (director == null)
            {
                forward = Vector3.forward;
                right = Vector3.right;
                return;
            }
            if (director.Mode == CameraMode.TwoPointFiveD)
            {
                // The side camera looks down -X, so screen-right is +Z: the direction every route runs.
                forward = Vector3.zero;
                right = Vector3.forward;
                return;
            }
            var yaw = Quaternion.Euler(0f, director._yaw, 0f);
            forward = yaw * Vector3.forward;
            right = yaw * Vector3.right;
        }

        void LateUpdate()
        {
            if (_player == null) return;

            bool canLook = !HUD.IsModal && Cursor.lockState == CursorLockMode.Locked && Mode != CameraMode.TwoPointFiveD;
            if (canLook)
            {
                float sensitivity = GameSettings.MouseSensitivity;
                _yaw += Input.GetAxis("Mouse X") * sensitivity;
                _pitch -= Input.GetAxis("Mouse Y") * sensitivity * (GameSettings.InvertY ? -1f : 1f);
            }
            _pitch = Mode == CameraMode.FirstPerson ? Mathf.Clamp(_pitch, -80f, 80f) : Mathf.Clamp(_pitch, -25f, 65f);

            var zone = FindZone(_player.transform.position + Vector3.up * 0.9f);
            if (zone != ActiveZone)
            {
                ActiveZone = zone;
                _manualMode = null;
            }
            if (!HUD.IsModal && Input.GetKeyDown(KeyCode.C)) ToggleManualMode();

            if (ActiveZone != null) _laneX = ActiveZone.LaneX;
            var desired = ActiveZone != null ? ActiveZone.Mode : _manualMode ?? CameraMode.ThirdPerson;
            if (desired != Mode)
            {
                Mode = desired;
                _transition = 0.6f;
                ApplyModeToPlayer();
            }

            ComputePose(out var position, out var rotation);
            _transition = Mathf.Max(0f, _transition - Time.deltaTime);
            if (Mode == CameraMode.FirstPerson && _transition <= 0f)
            {
                transform.SetPositionAndRotation(position, rotation);
                return;
            }
            float sharpness = _transition > 0f ? 6f : 14f;
            float k = 1f - Mathf.Exp(-sharpness * Time.deltaTime);
            transform.SetPositionAndRotation(Vector3.Lerp(transform.position, position, k), Quaternion.Slerp(transform.rotation, rotation, k));
        }

        void ToggleManualMode()
        {
            if (ActiveZone != null)
            {
                HUD.Toast($"This place is framed in {ActiveZone.Mode.Label()}.");
                return;
            }
            var next = Mode == CameraMode.FirstPerson ? CameraMode.ThirdPerson : CameraMode.FirstPerson;
            if (CurrentModule != null && !CurrentModule.Supports(next))
            {
                HUD.Toast($"This place does not support {next.Label()}.");
                return;
            }
            _manualMode = next;
        }

        CameraZone FindZone(Vector3 point)
        {
            foreach (var zone in CameraZone.All)
            {
                if (!zone.Area.Contains(point)) continue;
                if (zone.Module != null && !zone.Module.Supports(zone.Mode))
                {
                    if (_warned.Add(zone)) Debug.LogWarning($"[CameraDirector] Ignoring a {zone.Mode} zone in module {zone.Module.name}, which does not support it.");
                    continue;
                }
                return zone;
            }
            return null;
        }

        void ApplyModeToPlayer()
        {
            if (_player == null) return;
            _player.SetLane(Mode == CameraMode.TwoPointFiveD, _laneX);
            _player.SetVisualHidden(Mode == CameraMode.FirstPerson);
        }

        void ComputePose(out Vector3 position, out Quaternion rotation)
        {
            var feet = _player.transform.position;
            switch (Mode)
            {
                case CameraMode.FirstPerson:
                    position = feet + Vector3.up * eyeHeight;
                    rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                    break;

                case CameraMode.TwoPointFiveD:
                    var focus = new Vector3(_laneX, feet.y + 1.2f, feet.z + sideLead);
                    position = new Vector3(_laneX + sideDistance, feet.y + sideHeight + 1.2f, feet.z + sideLead);
                    rotation = Quaternion.LookRotation(focus - position, Vector3.up);
                    break;

                default:
                    var pivot = feet + Vector3.up * pivotHeight;
                    rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                    var back = rotation * Vector3.back;
                    float reach = distance;
                    if (Physics.SphereCast(pivot, collisionRadius, back, out RaycastHit hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        reach = Mathf.Max(0.6f, hit.distance - 0.05f);
                    position = pivot + back * reach;
                    break;
            }
        }
    }
}
