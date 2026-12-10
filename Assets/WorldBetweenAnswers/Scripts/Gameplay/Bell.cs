using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Bell Forest law: a kept promise rings clear and a broken promise rings in discord. A bell that
    /// holds evidence is always discordant, so listening is itself a way to investigate.
    /// </summary>
    public sealed class Bell : MonoBehaviour, IInteractable
    {
        public float Frequency = 220f;
        public bool Discordant;

        Transform _swing;
        AudioSource _source;
        float _angle;
        float _angularVelocity;
        string _clueId;
        string _clueText;
        bool _clueTaken;

        public bool HoldsEvidence => _clueId != null;

        public void Init(Transform swingPivot, float frequency)
        {
            _swing = swingPivot;
            Frequency = frequency;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 1f;
            _source.minDistance = 2f;
            _source.maxDistance = 40f;
            _source.rolloffMode = AudioRolloffMode.Logarithmic;
        }

        public void AttachClue(string id, string text)
        {
            _clueId = id;
            _clueText = text;
            Discordant = true;
        }

        public string Prompt => "Ring the bell";
        public bool CanInteract => true;

        public void Interact(PlayerInteractor interactor)
        {
            _source.PlayOneShot(ProceduralAudio.Bell(Frequency, Discordant));
            _angularVelocity += 120f;

            if (_clueId != null && !_clueTaken)
            {
                _clueTaken = true;
                if (MissionRuntime.Instance != null) MissionRuntime.Instance.CollectClue(_clueId, _clueText);
            }
            else
            {
                HUD.Toast(Discordant ? "The bell answers in discord. Whatever it promised was broken." : "A clear tone. This promise is still being kept.");
            }
        }

        void Update()
        {
            if (_swing == null) return;
            _angularVelocity += (-30f * _angle - 2.2f * _angularVelocity) * Time.deltaTime;
            _angle += _angularVelocity * Time.deltaTime;
            _swing.localRotation = Quaternion.Euler(_angle, 0f, 0f);
        }
    }
}
