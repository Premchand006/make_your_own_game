using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Tracks the live mission: evidence, the Counterproof, the companion, the choice and its
    /// consequences, and, in the finale, the reckoning with the Measure and the ending.
    /// </summary>
    public sealed class MissionRuntime : MonoBehaviour
    {
        public static MissionRuntime Instance { get; private set; }

        public MissionPlan Plan { get; private set; }
        public StoryState Story { get; private set; }
        public RunRecord Record { get; private set; }
        public GeneratedWorld World { get; private set; }
        public CompanionFollower Companion { get; private set; }

        public int CluesFound => _clues.Count;
        public bool CounterproofTaken { get; private set; }
        public bool Complete { get; private set; }
        public Consequence Chosen { get; private set; }
        public bool RevelationDelivered { get; private set; }
        /// <summary>The player overruled Iven's attempt to forbid the risky option on this expedition.</summary>
        public bool IvenChallengedThisRun { get; private set; }

        readonly HashSet<string> _clues = new HashSet<string>();

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Init(MissionPlan plan, StoryState story, RunRecord record, GeneratedWorld world, CompanionFollower companion)
        {
            Plan = plan;
            Story = story;
            Record = record;
            World = world;
            Companion = companion;
        }

        public string Objective
        {
            get
            {
                if (Complete) return Plan.Template.IsFinale
                    ? "The story is complete. [N] begin a new expedition in a world that can disagree."
                    : "Expedition complete. [R] replay this seed, [N] begin a new expedition.";
                if (CounterproofTaken) return Plan.Template.ChoicePrompt;
                if (Plan.Template.IsFinale)
                {
                    var arena = World.Arena;
                    if (arena == null || !arena.Begun) return "Walk to the heart of the Convergence, where the Measure waits.";
                    return $"Set down a Counterproof in each socket ({arena.Filled}/{arena.SocketCount}). Jump the rings of the Quiet.";
                }
                if (CluesFound < Plan.CluesRequired) return $"{Plan.Template.EvidenceObjective} ({CluesFound}/{Plan.CluesRequired})";
                return "Reach the end of the path and lift the Counterproof.";
            }
        }

        public void Log(string entry) => Record?.events.Add($"{Time.timeSinceLevelLoad:0.0}s {entry}");

        public void Bark(BarkEvent moment, bool repeatable = false)
        {
            if (Companion != null) Companion.Say(moment, repeatable);
        }

        public void Learn(StoryFact fact)
        {
            if (!Story.Learn(fact)) return;
            Log("learned " + fact);
            HUD.Toast("Learned: " + StoryCanon.Describe(fact));
            if (fact == StoryFact.QuietObserved) Bark(BarkEvent.Quiet);
        }

        public void CollectClue(string id, string text)
        {
            if (!_clues.Add(id)) return;
            Log("evidence " + id);
            HUD.Narrative($"Evidence {CluesFound} of {Plan.CluesRequired}", text);
            Bark(BarkEvent.Evidence);

            if (CluesFound != Plan.CluesRequired) return;
            foreach (var fact in Plan.Template.FactsOnAllClues) Learn(fact);
            if (Plan.Template.FactsOnAllClues.Contains(StoryFact.EchoReconstructed))
                HUD.Narrative("An echo", "For a moment the past returns to the shape it once had: a bed by the window, a coat on a hook, a voice halfway through a sentence. Then it is gone again.");
            HUD.Toast("Enough evidence. The Counterproof can be lifted.");
        }

        public void TakeCounterproof()
        {
            if (CounterproofTaken) return;
            CounterproofTaken = true;
            Learn(StoryFact.CounterproofFound);
            Log("counterproof taken");
            Bark(BarkEvent.Counterproof);
            if (HUD.Instance != null) HUD.Instance.ShowChoice();
        }

        /// <summary>Act V: every Counterproof is set down. The Measure has to listen, and then the final choice opens.</summary>
        public void BeginReckoning(int counterproofs)
        {
            Log("the reckoning");
            var lines = CharacterVoices.MeasureReckoning(Plan.Protagonist, Plan.Companion, counterproofs);
            if (HUD.Instance == null) return;
            HUD.Instance.ShowDialogue(lines, () =>
            {
                CounterproofTaken = true;
                HUD.Instance.ShowChoice();
            });
        }

        // ------------------------------------------------------------------ Iven, the cautious companion

        /// <summary>
        /// As a companion, Iven tries to forbid the riskiest option unless he trusts the protagonist.
        /// The player can overrule him, at a cost to that trust.
        /// </summary>
        public bool IsForbiddenByIven(Consequence option) =>
            option.Risky && Plan.Companion.Id == CharacterId.Iven && !IvenChallengedThisRun
            && Story.Trust(Plan.Protagonist.Id, CharacterId.Iven) < 2;

        public void ChallengeIven()
        {
            if (IvenChallengedThisRun) return;
            IvenChallengedThisRun = true;
            Story.AdjustTrust(Plan.Protagonist.Id, CharacterId.Iven, -1);
            Learn(StoryFact.IvenChallenged);
            HUD.Toast($"Iven: \"{CharacterVoices.IvenYields}\"");
            Log("challenged Iven");
        }

        // ------------------------------------------------------------------ The choice

        public void Choose(int index)
        {
            if (!CounterproofTaken || Complete) return;
            var options = Plan.Consequences;
            if (index < 0 || index >= options.Length) return;
            var choice = options[index];
            if (IsForbiddenByIven(choice)) return;

            Chosen = choice;
            Story.AdjustTrust(Plan.Protagonist.Id, Plan.Companion.Id, choice.Trust);
            Story.Lean(choice.Leaning, choice.LeaningDelta);
            foreach (var fact in choice.Grants) Learn(fact);
            Log("choice " + choice.Id);

            // The compiler and validator already guarantee this, but the runtime refuses to break order either way.
            var missing = Plan.Revelation.Requires.Where(f => !Story.Knows(f)).ToList();
            if (missing.Count == 0)
            {
                Story.MarkRevealed(Plan.Revelation.Id);
                foreach (var fact in Plan.Revelation.Grants) Learn(fact);
                RevelationDelivered = true;
                Log("revelation " + Plan.Revelation.Id);
            }
            else
            {
                Debug.LogError($"[MissionRuntime] Revelation '{Plan.Revelation.Title}' withheld: the story has not learned {string.Join(", ", missing)}.");
                Log("revelation withheld");
            }

            Story.ResolveDomain(Plan.Domain.Id);
            Story.ExpeditionsCompleted++;
            if (Plan.Template.IsFinale) Story.Ending = choice.Id;
            Complete = true;
            Story.Save();
            Record.outcome = choice.Id;
            SeedReplay.Save(Record);

            if (HUD.Instance == null) return;
            if (Plan.Template.IsFinale) HUD.Instance.ShowEnding();
            else HUD.Instance.ShowEpilogue();
        }
    }
}
