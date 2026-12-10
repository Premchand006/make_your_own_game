using System.Collections.Generic;

namespace WorldBetweenAnswers
{
    /// <summary>Acts IV and V of the main storyboard. They outrank every regular expedition once they unlock.</summary>
    public static partial class StoryCanon
    {
        public const int DomainsNeededForConvergence = 3;

        public static readonly MissionTemplate PlaceWhereWorldsAgree = new MissionTemplate
        {
            Id = "place-where-worlds-agree",
            Title = "The Place Where Worlds Agree",
            Summary = "Every route now leads to the Convergence, the site where the Measure was made. Cross the echoes of the domains you have changed, and find out how it began.",
            EvidenceObjective = "Gather the founders' records from the echoes of each domain",
            ChoicePrompt = "What will you do with the founders' records?",
            Domains = new[] { DomainId.Convergence },
            Verbs = (GameplayVerb[])System.Enum.GetValues(typeof(GameplayVerb)),
            RequiredCameraModes = new[] { CameraMode.ThirdPerson },
            Requires = new[] { StoryFact.MeasureOriginKnown },
            RetiredBy = new[] { StoryFact.OriginSiteFound },
            MinDomainsResolved = DomainsNeededForConvergence,
            Priority = 10,
            ConvergenceRoute = true,
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Tell every domain how the Measure began.", PositionB = "Spare the founders' descendants the knowledge of what was erased." },
                new Conflict { Principle = Principle.OrderVsFreedom, PositionA = "Some single account is needed, or the domains will tear apart again.", PositionB = "No single account should ever be allowed again." },
                new Conflict { Principle = Principle.FateVsFreeWill, PositionA = "Use what the Measure foresaw to prevent the next collapse.", PositionB = "Refuse its predictions: a foreseen future is not an owned one." },
                new Conflict { Principle = Principle.SacrificeVsConsent, PositionA = "Carry the founders' guilt yourselves, so no one else has to.", PositionB = "Let the founders' descendants decide what their history costs." }
            },
            Revelations = new[] { RevelationCanon.FirstThingErased },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "broadcast", Label = "Carry the dissent to every domain", Description = "Let every domain hear the warning that was erased first.",
                    Trust = 0, Leaning = Principle.TruthVsMercy, LeaningDelta = 1, Risky = true,
                    Projection = "Likely: the Measure's hold weakens in every domain at once (65%).",
                    Reactions = Voices(
                        "The first thing it erased was a disagreement. Of course it was. Let everyone hear it.",
                        "The founders broke faith with half of themselves. That is the oath that needs mending.",
                        "Nine people told the truth and were made to vanish. I'm not going to be the tenth.",
                        "I'll carry their voices. All nine of them.",
                        "If the warning spreads, the Measure loses its authority everywhere at once. Risky. Necessary, I think.")
                },
                new Consequence
                {
                    Id = "keep-record", Label = "Keep the record for the reckoning", Description = "Hold the founders' records until you can face the Measure with them.",
                    Trust = 1, Leaning = Principle.OrderVsFreedom, LeaningDelta = 1,
                    Projection = "Likely: the confrontation comes sooner, and on our terms (70%).",
                    Reactions = Voices(
                        "We'll bring it to the Measure itself. It should have to hear it first.",
                        "We hold it, and we promise to use it. Soon.",
                        "A secret with a deadline. I can live with that.",
                        "I'll keep it safe. I'm good at keeping things.",
                        "This keeps the most options open. That used to be the opposite of what I wanted.")
                },
                new Consequence
                {
                    Id = "ask-descendants", Label = "Ask the founders' descendants first", Description = "Let the founders' families decide how their ancestors' choice is told.",
                    Trust = 1, Leaning = Principle.SacrificeVsConsent, LeaningDelta = -1,
                    Projection = "Unclear: the descendants disagree with one another (90%).",
                    Reactions = Voices(
                        "Their ancestors, their history. I hate waiting. I'll wait.",
                        "We ask the people who carry the cost. Always.",
                        "They'll each want a different version. Good. That's the point.",
                        "They'll have to remember their ancestors as they were. Both halves.",
                        "I can't predict them. I'm learning to call that respect.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "read the founders' records before the Measure decides what they say" },
                { CharacterId.Orren, "learn what the founders promised one another, and whether they kept it" },
                { CharacterId.Kest, "find out who the founders pretended to be in front of one another" },
                { CharacterId.Nhal, "hear the dissent that was erased first" },
                { CharacterId.Iven, "find the place he was made, and learn what he was made for" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.Convergence, new[]
                    {
                        "A council record: eleven votes for a single account, nine against. The nine names are missing.",
                        "A warning, half-erased: '...a world that cannot disagree cannot correct itself...'",
                        "The founding vow of the Measure: 'No one will suffer for a mistake again.'",
                        "A list of possible futures, every one crossed out but one.",
                        "A child's drawing of the domains holding hands. Every child in it has the same face."
                    }
                }
            }
        };

        public static readonly MissionTemplate WorldThatCanDisagree = new MissionTemplate
        {
            Id = "world-that-can-disagree",
            Title = "A World That Can Disagree",
            Summary = "The Measure waits at the heart of the Convergence. Set down the Counterproofs you have gathered, and decide how the domains will hold together.",
            EvidenceObjective = "Set down a Counterproof in each socket",
            ChoicePrompt = "How will the domains hold together?",
            Domains = new[] { DomainId.Convergence },
            Verbs = (GameplayVerb[])System.Enum.GetValues(typeof(GameplayVerb)),
            RequiredCameraModes = new[] { CameraMode.ThirdPerson },
            Requires = new[] { StoryFact.OriginSiteFound },
            RetiredBy = new[] { StoryFact.WorldCanDisagree },
            Priority = 20,
            IsFinale = true,
            Beats = new[] { ModuleKind.FinalArena },
            MinClues = 0,
            MaxClues = 0,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.OrderVsFreedom, PositionA = "Keep the Measure's protection: the domains still need it.", PositionB = "End its authority: no single account, ever again." },
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Make the Measure answer for everything it erased.", PositionB = "Let it be changed without being punished." },
                new Conflict { Principle = Principle.FateVsFreeWill, PositionA = "Keep its foresight, so it can warn of disasters.", PositionB = "Let the future be unforeseen." },
                new Conflict { Principle = Principle.MemoryVsRenewal, PositionA = "Restore everything it erased.", PositionB = "Restore the connections, and let what was lost stay lost." }
            },
            Revelations = new[] { RevelationCanon.WorldCanDisagree },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "teach", Label = "Teach it to hold contradictions", Description = "Rebuild the Measure as an archive of disagreements: it may warn, but it may never erase.",
                    Trust = 1, Leaning = Principle.OrderVsFreedom, LeaningDelta = 1,
                    Projection = "Likely: fewer catastrophes, and far more arguments (70%).",
                    EndingText = "The Measure wakes changed. It still sees catastrophes coming, and it still speaks of them, but now it speaks in every voice that disagrees. The domains reconnect around an archive of contradictions, and every account has somewhere to stand.",
                    Reactions = Voices(
                        "It keeps every account now and silences none. I'll be checking its records for the rest of my life.",
                        "It made a vow to prevent suffering. We've renegotiated the terms, and everyone affected had a voice.",
                        "It finally understands people can be two things at once. Took it long enough.",
                        "Nothing it holds will be lost again, and nothing will be forced to stay.",
                        "It can still see the futures. It just can't choose them for anyone. Neither can I. That's a relief.")
                },
                new Consequence
                {
                    Id = "divide", Label = "Divide it among the domains", Description = "Break the Measure into many small ones, each answerable to the people of its own domain.",
                    Trust = 1, Leaning = Principle.OrderVsFreedom, LeaningDelta = -1,
                    Projection = "Likely: some domains thrive, some struggle, and all stay connected (60%).",
                    EndingText = "The Measure is divided into small, fallible keepers, one for each domain, each answerable to the people who live under its law. The connections between the domains hold, because the domains keep choosing to hold them.",
                    Reactions = Voices(
                        "Small enough to question. That's the size every power should be.",
                        "Each domain keeps its own promise, and answers for it.",
                        "Every domain gets its own story, and they have to talk to each other to connect. Perfect.",
                        "Each one will remember differently. That's how it should have been from the start.",
                        "Six measures, six sets of futures, none of them complete. I find I'm glad.")
                },
                new Consequence
                {
                    Id = "silence", Label = "Silence it and carry the connections by hand", Description = "Let the Measure sleep. The bridges between the domains will be people instead.",
                    Trust = 0, Leaning = Principle.FateVsFreeWill, LeaningDelta = -1, Risky = true,
                    Projection = "Unknowable. That is what this choice is.",
                    EndingText = "The Measure sleeps. Nothing can make the domains agree any more, so they learn to reach one another anyway. Travellers carry news, arguments and apologies across the thresholds. It is slower and more dangerous, and nothing is ever settled for good.",
                    Reactions = Voices(
                        "No more single account. Just us, carrying the truth between worlds and arguing about it.",
                        "A vow with no machine behind it, only people keeping it. It's the hardest kind, and the only kind that ever meant anything.",
                        "No one decides for anyone now. We'll have to talk. A lot.",
                        "It will be remembered. I'll make sure of that too.",
                        "I can't see the futures any more. I think they were never mine to see.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "make the Measure hear every account it erased" },
                { CharacterId.Orren, "renegotiate the vow the Measure made, with everyone it binds" },
                { CharacterId.Kest, "say exactly what they believe, once, to the thing that made everyone the same" },
                { CharacterId.Nhal, "give every erased voice back a place to be heard" },
                { CharacterId.Iven, "face the thing that made him, and choose for himself" }
            }
        };
    }
}
