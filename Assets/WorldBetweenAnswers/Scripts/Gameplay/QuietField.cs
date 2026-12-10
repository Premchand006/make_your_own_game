using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Where the Quiet has advanced. Walking into it teaches the story that the Quiet exists. The
    /// AmbientScore loses its counter-melody inside.
    /// </summary>
    public sealed class QuietField : MonoBehaviour
    {
        public static readonly List<QuietField> All = new List<QuietField>();

        public Bounds Area;
        bool _witnessed;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public static bool Contains(Vector3 point)
        {
            foreach (var field in All)
                if (field.Area.Contains(point)) return true;
            return false;
        }

        void Update()
        {
            if (_witnessed) return;
            var game = GameBootstrap.Instance;
            if (game == null || game.Player == null) return;
            if (!Area.Contains(game.Player.transform.position + Vector3.up)) return;

            _witnessed = true;
            if (MissionRuntime.Instance != null)
            {
                MissionRuntime.Instance.Learn(StoryFact.QuietObserved);
                MissionRuntime.Instance.Bark(BarkEvent.Quiet);
            }
            HUD.Narrative("The Quiet",
                "The grass grows in perfect rows. Every statue has been repaired, and every repaired face is the same face. " +
                "The music has lost its counter-melody. Nothing here is broken. Nothing here can surprise you.");
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.9f, 0.9f, 1f, 0.5f);
            Gizmos.DrawWireCube(Area.center, Area.size);
        }
    }
}
