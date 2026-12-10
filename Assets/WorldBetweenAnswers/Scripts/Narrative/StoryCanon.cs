using System.Collections.Generic;
using System.Linq;

namespace WorldBetweenAnswers
{
    /// <summary>Facts the story can know. Revelations require some and grant others, which fixes their order.</summary>
    public enum StoryFact
    {
        DoorAppeared,
        QuietObserved,
        CounterproofFound,
        EchoReconstructed,
        MeasureIdentified,
        LocalTruthRestored,
        MeasureOriginKnown,
        OriginSiteFound,
        WorldCanDisagree,
        IvenChallenged
    }

    /// <summary>The kinds of authored level module the world generator can assemble.</summary>
    public enum ModuleKind
    {
        Start,
        Steps,
        Ramp,
        Gap,
        BellGrove,
        InvestigationRoom,
        Trial25D,
        QuietField,
        Altar,
        DawnRelay,
        BranchFork,
        TideWalk,
        DriftIslands,
        FinalArena
    }

    /// <summary>One required beat of a route. Domain is set when the beat is an echo of another domain (the Convergence route).</summary>
    public struct Beat
    {
        public ModuleKind Kind;
        public DomainId? Domain;

        public Beat(ModuleKind kind, DomainId? domain = null)
        {
            Kind = kind;
            Domain = domain;
        }

        public override string ToString() => Domain.HasValue ? $"{Kind} ({Domain.Value})" : Kind.ToString();
    }

    public sealed class Revelation
    {
        public string Id;
        public string Title;
        public string Text;
        public StoryFact[] Requires = new StoryFact[0];
        public StoryFact[] Grants = new StoryFact[0];
        /// <summary>Null for story-wide revelations; otherwise only expeditions in this domain can reveal it.</summary>
        public DomainId? Domain;
        /// <summary>A fixed major revelation about the Measure. Always preferred when reachable.</summary>
        public bool IsMajor;
        /// <summary>Moves the main story forward, so it can only ever be revealed once.</summary>
        public bool IsBackbone;
    }

    /// <summary>A conflict between two defensible beliefs. Neither position is marked as correct.</summary>
    public sealed class Conflict
    {
        public Principle Principle;
        public string PositionA;
        public string PositionB;
    }

    public sealed class Consequence
    {
        public string Id;
        public string Label;
        public string Description;
        /// <summary>Change in trust between the protagonist and the companion.</summary>
        public int Trust;
        public Principle Leaning;
        public int LeaningDelta;
        public StoryFact[] Grants = new StoryFact[0];
        /// <summary>The option Iven, as a cautious companion, tries to forbid.</summary>
        public bool Risky;
        /// <summary>What Iven's Probability Sight shows about this option when he is the protagonist.</summary>
        public string Projection;
        /// <summary>For the final choice: the ending narration.</summary>
        public string EndingText;
        public Dictionary<CharacterId, string> Reactions = new Dictionary<CharacterId, string>();

        public string ReactionOf(CharacterId id) => Reactions.TryGetValue(id, out var line) ? line : "...";
    }

    /// <summary>A mission structure. The compiler fills in the six elements of the mission formula from it.</summary>
    public sealed class MissionTemplate
    {
        public string Id;
        public string Title;
        public string Summary;
        public string EvidenceObjective;
        public string ChoicePrompt = "What is the Counterproof for?";
        public DomainId[] Domains;
        public GameplayVerb[] Verbs;
        public CameraMode[] RequiredCameraModes;
        public StoryFact[] Requires = new StoryFact[0];
        /// <summary>Once the story knows any of these, the template is no longer offered.</summary>
        public StoryFact[] RetiredBy = new StoryFact[0];
        public int MinDomainsResolved;
        /// <summary>Main-story templates outrank regular expeditions so the backbone always moves forward.</summary>
        public int Priority;
        /// <summary>The route is assembled from echoes of the domains the player has already changed.</summary>
        public bool ConvergenceRoute;
        /// <summary>The final confrontation: no evidence, a reckoning instead of an altar, and an ending.</summary>
        public bool IsFinale;
        public ModuleKind[] Beats = new ModuleKind[0];
        public int MinClues;
        public int MaxClues;
        public StoryFact[] FactsOnAllClues = new StoryFact[0];
        public Conflict[] Conflicts;
        public Revelation[] Revelations;
        public Consequence[] Consequences;
        public Dictionary<CharacterId, string> Wants;
        public Dictionary<DomainId, string[]> ClueTexts = new Dictionary<DomainId, string[]>();

        /// <summary>Facts the mission itself is certain to teach before its choice is made.</summary>
        public IEnumerable<StoryFact> GuaranteedFacts =>
            (IsFinale ? new StoryFact[0] : new[] { StoryFact.CounterproofFound }).Concat(FactsOnAllClues);
    }

    /// <summary>
    /// Fixed narrative canon: revelations, mission structures and character voices. Everything here
    /// is authored; the compiler only chooses and combines. The canon is split across the
    /// Narrative/Canon folder.
    /// </summary>
    public static partial class StoryCanon
    {
        public static MissionTemplate[] Templates => _templates ?? (_templates = new[]
        {
            RecoverCounterproof,
            RestoreOathPath,
            RoomThatRemembersNothing,
            CarryTheDawn,
            BranchNotTaken,
            WhatTheTideKeeps,
            CoastAboveTheSky,
            PlaceWhereWorldsAgree,
            WorldThatCanDisagree
        });

        static MissionTemplate[] _templates;

        /// <summary>Builds a reaction table with one line per character, in roster order.</summary>
        static Dictionary<CharacterId, string> Voices(string veyra, string orren, string kest, string nhal, string iven) =>
            new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, veyra },
                { CharacterId.Orren, orren },
                { CharacterId.Kest, kest },
                { CharacterId.Nhal, nhal },
                { CharacterId.Iven, iven }
            };

        public static string Describe(StoryFact fact)
        {
            switch (fact)
            {
                case StoryFact.DoorAppeared: return "A door appeared where no door should exist.";
                case StoryFact.QuietObserved: return "You have seen the Quiet with your own eyes.";
                case StoryFact.CounterproofFound: return "You hold a Counterproof: evidence that one account is not enough.";
                case StoryFact.EchoReconstructed: return "Something erased briefly returned as an echo.";
                case StoryFact.MeasureIdentified: return "The Quiet has a cause: the Measure. Iven can now join an expedition.";
                case StoryFact.LocalTruthRestored: return "A local account has been made whole again.";
                case StoryFact.MeasureOriginKnown: return "You know why the Measure was built, and what it got right.";
                case StoryFact.OriginSiteFound: return "You have found where the Measure was made, and what it erased first.";
                case StoryFact.WorldCanDisagree: return "The domains can hold conflicting truths again.";
                case StoryFact.IvenChallenged: return "You refused to let Iven choose for you.";
                default: return fact.ToString();
            }
        }
    }
}
