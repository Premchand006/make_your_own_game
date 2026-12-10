using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace WorldBetweenAnswers
{
    [Serializable]
    public sealed class StoryStateData
    {
        public List<string> facts = new List<string>();
        public List<string> revealed = new List<string>();
        public List<int> leanings = new List<int>();
        /// <summary>"Veyra|Orren=2" entries; pairs are stored in roster order.</summary>
        public List<string> trust = new List<string>();
        public List<string> domainsResolved = new List<string>();
        public int expeditionsCompleted;
        public string ending = "";
    }

    /// <summary>
    /// Story progress that persists between expeditions: known facts, revealed beats, the
    /// relationships between the five protagonists, the domains the player has changed, and the
    /// moral leanings of every choice.
    /// </summary>
    public sealed class StoryState
    {
        static readonly int PrincipleCount = Enum.GetValues(typeof(Principle)).Length;
        static string SavePath => Path.Combine(Application.persistentDataPath, "story.json");

        readonly HashSet<StoryFact> _facts = new HashSet<StoryFact>();
        readonly HashSet<string> _revealed = new HashSet<string>();
        readonly int[] _leanings = new int[PrincipleCount];
        readonly Dictionary<string, int> _trust = new Dictionary<string, int>();
        readonly List<DomainId> _domainsResolved = new List<DomainId>();

        public int ExpeditionsCompleted { get; set; }
        /// <summary>The consequence id of the final choice, once the game has been completed.</summary>
        public string Ending { get; set; } = "";
        public IEnumerable<StoryFact> Facts => _facts;
        public IReadOnlyList<DomainId> DomainsResolved => _domainsResolved;

        public bool Knows(StoryFact fact) => _facts.Contains(fact);
        public bool Learn(StoryFact fact) => _facts.Add(fact);
        public bool HasRevealed(string revelationId) => _revealed.Contains(revelationId);
        public void MarkRevealed(string revelationId) => _revealed.Add(revelationId);
        public void Lean(Principle principle, int delta) => _leanings[(int)principle] += delta;
        public int Leaning(Principle principle) => _leanings[(int)principle];

        public void ResolveDomain(DomainId domain)
        {
            if (domain != DomainId.Convergence && !_domainsResolved.Contains(domain)) _domainsResolved.Add(domain);
        }

        // ------------------------------------------------------------------ Relationships

        static string PairKey(CharacterId a, CharacterId b) => a <= b ? $"{a}|{b}" : $"{b}|{a}";

        /// <summary>Trust between two protagonists, from -5 to 5.</summary>
        public int Trust(CharacterId a, CharacterId b) => a == b ? 0 : _trust.TryGetValue(PairKey(a, b), out int value) ? value : 0;

        public void AdjustTrust(CharacterId a, CharacterId b, int delta)
        {
            if (a == b || delta == 0) return;
            _trust[PairKey(a, b)] = Mathf.Clamp(Trust(a, b) + delta, -5, 5);
        }

        // ------------------------------------------------------------------ Acts

        public bool GameComplete => Knows(StoryFact.WorldCanDisagree);

        /// <summary>1 to 5 follow the main storyboard; 6 is the post-game epilogue.</summary>
        public int Act
        {
            get
            {
                if (Knows(StoryFact.WorldCanDisagree)) return 6;
                if (Knows(StoryFact.OriginSiteFound)) return 5;
                if (Knows(StoryFact.MeasureOriginKnown)) return _domainsResolved.Count >= StoryCanon.DomainsNeededForConvergence ? 4 : 3;
                if (Knows(StoryFact.MeasureIdentified)) return 2;
                return 1;
            }
        }

        public static string ActName(int act)
        {
            switch (act)
            {
                case 1: return "Act I: The Impossible Arrival";
                case 2: return "Act II: The Contradictions";
                case 3: return "Act III: The Measure Was Right About Something";
                case 4: return "Act IV: The Place Where Worlds Agree";
                case 5: return "Act V: A World That Can Disagree";
                case 6: return "Epilogue: The Domains Reconnected";
                default: return "";
            }
        }

        /// <summary>What the player should do next to move the main story forward.</summary>
        public string NextStep
        {
            get
            {
                switch (Act)
                {
                    case 1: return "Witness the Quiet and recover a Counterproof to learn what is causing it.";
                    case 2: return "Recover another Counterproof to learn what the Measure was built for.";
                    case 3:
                        int remaining = StoryCanon.DomainsNeededForConvergence - _domainsResolved.Count;
                        return $"Change {remaining} more domain{(remaining == 1 ? "" : "s")} to open the way to the Convergence.";
                    case 4: return "The road leads to the Convergence, where the Measure was made.";
                    case 5: return "The Measure waits. Bring your Counterproofs to it.";
                    default: return "The story is complete. Expeditions continue in a world that can disagree.";
                }
            }
        }

        // ------------------------------------------------------------------ Persistence

        public static StoryState NewGame()
        {
            var state = new StoryState();
            state.Learn(StoryFact.DoorAppeared);
            return state;
        }

        public StoryStateData ToData()
        {
            var data = new StoryStateData { expeditionsCompleted = ExpeditionsCompleted, ending = Ending ?? "" };
            foreach (var fact in _facts) data.facts.Add(fact.ToString());
            data.revealed.AddRange(_revealed);
            data.leanings.AddRange(_leanings);
            foreach (var pair in _trust) data.trust.Add($"{pair.Key}={pair.Value}");
            data.domainsResolved.AddRange(_domainsResolved.Select(d => d.ToString()));
            return data;
        }

        public static StoryState FromData(StoryStateData data)
        {
            var state = NewGame();
            if (data == null) return state;
            foreach (var name in data.facts)
                if (Enum.TryParse(name, out StoryFact fact)) state._facts.Add(fact);
            foreach (var id in data.revealed) state._revealed.Add(id);
            for (int i = 0; i < data.leanings.Count && i < PrincipleCount; i++) state._leanings[i] = data.leanings[i];
            foreach (var entry in data.trust)
            {
                int eq = entry.IndexOf('=');
                if (eq > 0 && int.TryParse(entry.Substring(eq + 1), out int value)) state._trust[entry.Substring(0, eq)] = value;
            }
            foreach (var name in data.domainsResolved)
                if (Enum.TryParse(name, out DomainId domain)) state.ResolveDomain(domain);
            state.ExpeditionsCompleted = data.expeditionsCompleted;
            state.Ending = data.ending ?? "";
            return state;
        }

        public void Save()
        {
            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(ToData(), true));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[StoryState] Could not save story progress: {e.Message}");
            }
        }

        public static StoryState LoadOrNew()
        {
            try
            {
                if (File.Exists(SavePath)) return FromData(JsonUtility.FromJson<StoryStateData>(File.ReadAllText(SavePath)));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[StoryState] Saved story progress is unreadable, starting fresh: {e.Message}");
            }
            return NewGame();
        }

        public static void DeleteSave()
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
        }
    }
}
