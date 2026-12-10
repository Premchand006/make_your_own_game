using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>A piece of evidence the official account leaves out. It can be locked behind the protagonist's ability.</summary>
    public sealed class Clue : MonoBehaviour, IInteractable
    {
        public string Id;
        [TextArea] public string Text;
        public bool Collected;
        public bool Locked;
        public string LockedHint;

        Renderer _renderer;
        Material _spentMaterial;

        public static Clue Create(ClueSpot spot, string id, string text, MaterialPalette palette)
        {
            var go = Geo.Box(spot.Parent, "Evidence", spot.Position + Vector3.up * 0.04f, new Vector3(0.42f, 0.08f, 0.3f), palette.Accent);
            var clue = go.AddComponent<Clue>();
            clue.Id = id;
            clue.Text = text;
            clue._renderer = go.GetComponent<Renderer>();
            clue._spentMaterial = palette.Spent;
            return clue;
        }

        public void Lock(string hint)
        {
            Locked = true;
            LockedHint = hint;
        }

        public void Unlock() => Locked = false;

        public string Prompt => Locked ? LockedHint : "Examine the evidence";
        public bool CanInteract => !Collected;

        public void Interact(PlayerInteractor interactor)
        {
            if (Locked)
            {
                HUD.Toast(LockedHint);
                return;
            }
            Collected = true;
            if (_renderer != null && _spentMaterial != null) _renderer.sharedMaterial = _spentMaterial;
            if (MissionRuntime.Instance != null) MissionRuntime.Instance.CollectClue(Id, Text);
        }
    }
}
