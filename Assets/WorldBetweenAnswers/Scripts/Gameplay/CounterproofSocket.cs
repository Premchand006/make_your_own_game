using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>A socket before the Measure that holds the Counterproof from one domain the player changed.</summary>
    public sealed class CounterproofSocket : MonoBehaviour, IInteractable
    {
        ArenaDirector _arena;
        Material _accent;
        bool _filled;

        public DomainDefinition Domain { get; private set; }

        public void Init(ArenaDirector arena, DomainDefinition domain, Material accent)
        {
            _arena = arena;
            Domain = domain;
            _accent = accent;
        }

        public string Prompt => _arena != null && !_arena.Begun
            ? "Approach the Measure first"
            : $"Set down the Counterproof from {Domain.Name}";

        public bool CanInteract => !_filled;

        public void Interact(PlayerInteractor interactor)
        {
            if (_filled || _arena == null) return;
            if (!_arena.Begun)
            {
                HUD.Toast("The Measure has not noticed you yet. Walk into the arena.");
                return;
            }

            _filled = true;
            var top = transform.position + Vector3.up * 0.65f;
            var proof = Geo.Box(transform.parent, "Counterproof", top + Vector3.up * 0.1f, new Vector3(0.6f, 0.05f, 0.75f), _accent, collider: false);
            proof.transform.rotation = Quaternion.Euler(-20f, transform.eulerAngles.y, 0f);
            Geo.PointLight(transform.parent, top + Vector3.up * 1.2f, Domain.Accent, 6f, 1.5f);
            HUD.Narrative(Domain.Name, Domain.Law + "\n\nThe Measure cannot make this account agree with the others. It holds anyway.");
            _arena.OnSocketFilled(this);
        }
    }
}
