using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>A relay mirror. Each turn rotates it 45 degrees.</summary>
    public sealed class LightMirror : MonoBehaviour, IInteractable
    {
        Transform _pane;
        float _yaw;
        float _shownYaw;

        public void Init(Transform pane, float yaw)
        {
            _pane = pane;
            _yaw = yaw;
            _shownYaw = yaw;
            _pane.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public string Prompt => "Turn the mirror";
        public bool CanInteract => true;

        public void Interact(PlayerInteractor interactor)
        {
            _yaw = Mathf.Repeat(_yaw + 45f, 180f);
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"mirror turned to {_yaw:0}");
        }

        void Update()
        {
            if (_pane == null) return;
            _shownYaw = Mathf.MoveTowardsAngle(_shownYaw, _yaw, 240f * Time.deltaTime);
            _pane.rotation = Quaternion.Euler(0f, _shownYaw, 0f);
        }
    }
}
