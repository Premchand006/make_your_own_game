using System.Collections.Generic;

namespace WorldBetweenAnswers
{
    /// <summary>One signature mission for each of the four domains added after the vertical slice.</summary>
    public static partial class StoryCanon
    {
        public static readonly MissionTemplate CarryTheDawn = new MissionTemplate
        {
            Id = "carry-the-dawn",
            Title = "Carry the Dawn",
            Summary = "The city's dawn has stalled between towers. Relay the light, and find out why the official story blames one person.",
            EvidenceObjective = "Gather the memories the city stopped acknowledging",
            Domains = new[] { DomainId.CityThatBorrowsDawn },
            Verbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Cross, GameplayVerb.Negotiate },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.FirstPerson },
            Beats = new[] { ModuleKind.DawnRelay, ModuleKind.Gap, ModuleKind.InvestigationRoom, ModuleKind.Altar },
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Publish the full account of the dawn failure.", PositionB = "Spare the engineer's family another public reckoning." },
                new Conflict { Principle = Principle.JusticeVsRevenge, PositionA = "Name the council that let the mechanism fail.", PositionB = "Fix the mechanism and let blame go." },
                new Conflict { Principle = Principle.OrderVsFreedom, PositionA = "Keep the simplified history: the city's peace was built on it.", PositionB = "Let the city argue about its past, even if dawn comes late while it does." },
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Keep serving the towers, as the city expects.", PositionB = "Step out of the role the city gave you and say what you saw." },
                new Conflict { Principle = Principle.DutyVsCompassion, PositionA = "Keep the dawn moving, whatever it costs the tower-keepers.", PositionB = "Let the dawn wait while the keepers grieve." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.BlameWasAssigned },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "acknowledge", Label = "Make the city acknowledge everything", Description = "Feed the towers every memory, including the ones that indict the council.",
                    Trust = -1, Leaning = Principle.TruthVsMercy, LeaningDelta = 1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: protests for a season, then a dawn that arrives on time for good (60%).",
                    Reactions = Voices(
                        "Dawn on time, and the truth with it. Let's see if they can stand in that light.",
                        "The council will answer for it. I'll stand with whoever has to ask the questions.",
                        "Every district gets the same story. First time in a century, probably.",
                        "The city remembers properly now. Some of it will hurt for a long time.",
                        "Unrest is likely. So is a better mechanism. Both at once, which I didn't think could happen.")
                },
                new Consequence
                {
                    Id = "clear-name", Label = "Clear the engineer's name quietly", Description = "Restore the dawn and correct the record without a public reckoning.",
                    Trust = 1, Leaning = Principle.JusticeVsRevenge, LeaningDelta = -1,
                    Projection = "Likely: the family is left in peace, and the council keeps its power (70%).",
                    Reactions = Voices(
                        "A corrected record nobody reads. Better than nothing. Not much better.",
                        "Her family can walk the streets again. That's worth a quieter truth.",
                        "Quiet corrections. Those are the ones people actually believe.",
                        "Her name is spoken right again. I'll keep saying it.",
                        "Lowest unrest, modest repair. I can live with modest.")
                },
                new Consequence
                {
                    Id = "let-argue", Label = "Let the districts argue it out", Description = "Relay the dawn by hand while the city decides what it is willing to remember.",
                    Trust = 0, Leaning = Principle.OrderVsFreedom, LeaningDelta = -1,
                    Projection = "Unclear: late dawns for months (80%); what follows cannot be seen.",
                    Reactions = Voices(
                        "Arguments in the street. Finally, people asking questions out loud.",
                        "I'll carry the light myself until they decide. A promise with an end date.",
                        "Everyone talking at once. I know exactly how to survive in that.",
                        "They'll have to remember together to decide. That's how it should be.",
                        "Too many variables. For once, I'm not going to try to reduce them.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "learn who decided one person should carry the blame for the dawn" },
                { CharacterId.Orren, "keep the dawn moving, as the tower-keepers swore it would" },
                { CharacterId.Kest, "find out which version of the disaster each district was told" },
                { CharacterId.Nhal, "recover the memories the dawn mechanism is starving for" },
                { CharacterId.Iven, "find the dawn schedule that causes the least harm" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.CityThatBorrowsDawn, new[]
                    {
                        "A tower log: dawn arrived three minutes late every day for a year before the disaster.",
                        "A statue of the engineer blamed for the failure. Someone keeps leaving flowers at its feet.",
                        "A copper plate listing the memories that power the eastern tower. Half the lines have been scraped smooth.",
                        "A child's question chalked on a wall: 'Who decided it was her fault?'",
                        "Maintenance orders for the relay mirrors, all signed by the council, none carried out."
                    }
                }
            }
        };

        public static readonly MissionTemplate BranchNotTaken = new MissionTemplate
        {
            Id = "branch-not-taken",
            Title = "The Branch Not Taken",
            Summary = "The Quiet is pruning the Orchard of Almosts. Choose which branch to walk, and decide what the orchard should keep.",
            EvidenceObjective = "Gather the choices that were never made",
            Domains = new[] { DomainId.OrchardOfAlmosts },
            Verbs = new[] { GameplayVerb.Cross, GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Evade },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.TwoPointFiveD },
            Beats = new[] { ModuleKind.BranchFork, ModuleKind.Trial25D, ModuleKind.InvestigationRoom, ModuleKind.Altar },
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.FateVsFreeWill, PositionA = "Prune what is almost certain to hurt: some futures should not be offered.", PositionB = "Let the orchard keep every possibility, even the painful ones." },
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Return to the life you wanted, as the orchard offers.", PositionB = "Stay who you became, even if it is not who you meant to be." },
                new Conflict { Principle = Principle.MemoryVsRenewal, PositionA = "Preserve the fallen fruit of every unmade choice.", PositionB = "Let the old possibilities rot so new ones can grow." },
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Show the villagers the lives they could have had.", PositionB = "Spare them the sight of a happiness they can never reach." },
                new Conflict { Principle = Principle.LoyaltyVsConscience, PositionA = "Stand by the companion who wants to walk into their almost.", PositionB = "Tell them it is a cage that only looks like a home." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.PrunedBranches },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "regrow", Label = "Let every branch grow back", Description = "Undo the pruning, painful branches included.",
                    Trust = 0, Leaning = Principle.FateVsFreeWill, LeaningDelta = -1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: villagers lose weeks wandering their almosts; most come back (65%).",
                    Reactions = Voices(
                        "Every possibility, even the ugly ones. That's what an honest orchard looks like.",
                        "I saw the branch where I opened the gate. I'll keep walking past it. That's my choice to make.",
                        "So many lives I could have been. I'm going to stop counting them.",
                        "The voice I keep has a branch here. I'll visit it. I won't move in.",
                        "I saw the branch I came from. I'm leaving it growing. I don't know why that matters so much.")
                },
                new Consequence
                {
                    Id = "prune-cruel", Label = "Prune only the cruellest branches", Description = "Cut away the futures built on deliberate cruelty, and nothing else.",
                    Trust = 1, Leaning = Principle.FateVsFreeWill, LeaningDelta = 1,
                    Projection = "Likely: a calmer orchard, and fewer unexpected kindnesses (70%).",
                    Reactions = Voices(
                        "We just decided which futures people are allowed to imagine. I need us to remember we did that.",
                        "A careful cut. I'll stand by it, and I'll come back to check it.",
                        "Gardening, with consequences. I'm not sure I like how easy it felt.",
                        "Some branches deserved to be forgotten. I didn't think I'd ever say that.",
                        "This is close to what the Measure does. The difference is that we'll be here to answer for it.")
                },
                new Consequence
                {
                    Id = "plant-new", Label = "Plant something no one has chosen yet", Description = "Let the old branches fall, and graft a new tree from this moment.",
                    Trust = 1, Leaning = Principle.MemoryVsRenewal, LeaningDelta = -1,
                    Projection = "Nothing to see: this tree has no futures yet.",
                    Reactions = Voices(
                        "A tree with no history to hide. I'll write down where it came from anyway.",
                        "A new promise, made by everyone who's here. That one I can keep.",
                        "No old role to play on this one. That's terrifying. I like it.",
                        "The old fruit will fall. I'll remember where it grew. Then I'll let it go.",
                        "No projection. Nothing to see yet. That's the point, isn't it?")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "see what the orchard shows of the famine she could not stop" },
                { CharacterId.Orren, "learn what would have happened if he had opened the floodgate" },
                { CharacterId.Kest, "find the branch where they never had to pretend" },
                { CharacterId.Nhal, "find the branch where the voice they keep still has a name" },
                { CharacterId.Iven, "see the branch he was taken from, and decide whether he wants it back" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.OrchardOfAlmosts, new[]
                    {
                        "A fruit that shows a wedding that never happened. Both families are smiling.",
                        "Pruning shears made of something perfectly smooth and perfectly cold.",
                        "A grafting tag: 'Joined to the branch where they forgave each other.' The branch is gone.",
                        "Two paths carved into the same bark. One has healed over.",
                        "A letter that was never sent, ripening on the vine."
                    }
                }
            }
        };

        public static readonly MissionTemplate WhatTheTideKeeps = new MissionTemplate
        {
            Id = "what-the-tide-keeps",
            Title = "What the Tide Keeps",
            Summary = "At low tide the Salt Archive gives up its echoes. One of them is a lie, preserved as carefully as the truth.",
            EvidenceObjective = "Listen to the echoes the tide leaves behind",
            Domains = new[] { DomainId.SaltArchive },
            Verbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Cross },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.FirstPerson },
            Beats = new[] { ModuleKind.TideWalk, ModuleKind.InvestigationRoom, ModuleKind.Altar },
            MinClues = 3,
            MaxClues = 4,
            FactsOnAllClues = new[] { StoryFact.EchoReconstructed },
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.MemoryVsRenewal, PositionA = "Keep every echo, true or false: the archive's purpose is to keep.", PositionB = "Let the tide take the false echoes back." },
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Tell the islanders which of their memories are lies.", PositionB = "Let them keep the comforting false ones." },
                new Conflict { Principle = Principle.OrderVsFreedom, PositionA = "Let one keeper decide what the archive holds.", PositionB = "Let anyone add to the archive, lies included." },
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Keep serving the archive as its keepers always have.", PositionB = "Take back the memories you lent it, and be yourself again." },
                new Conflict { Principle = Principle.DutyVsCompassion, PositionA = "Keep the keepers' oath to preserve everything.", PositionB = "Break it for the islanders who are drowning in old grief." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.ArchiveKeptALie },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "keep-all", Label = "Keep every echo", Description = "Mark nothing. The archive preserves; it does not judge.",
                    Trust = 0, Leaning = Principle.MemoryVsRenewal, LeaningDelta = 1,
                    Projection = "Likely: nothing improves and nothing is lost (75%).",
                    Reactions = Voices(
                        "A lie on the shelf next to the truth, unlabelled. I'm going to have nightmares about this archive.",
                        "The keepers promised to preserve. I won't be the one to break that promise.",
                        "Everyone gets to keep their favourite version. I know how that ends. Usually.",
                        "Everything stays. I understand that more than I want to.",
                        "High confusion, stable over time. The Measure would hate this. That's interesting.")
                },
                new Consequence
                {
                    Id = "mark-lies", Label = "Mark the lies, but keep them", Description = "Keep every echo, and label the false ones as false.",
                    Trust = 1, Leaning = Principle.TruthVsMercy, LeaningDelta = 1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: a painful season of correction, then real trust in the archive (60%).",
                    Reactions = Voices(
                        "Preserved and labelled. That's what an archive is supposed to be.",
                        "Nothing broken, nothing hidden. A good keeping.",
                        "Labelled lies. Some people are going to be very upset with their labels.",
                        "The true ones are easier to hear now.",
                        "Distress spikes, then trust in the archive rises. I can see the curve. I didn't expect it to bend that way.")
                },
                new Consequence
                {
                    Id = "release", Label = "Let the tide take the false echoes", Description = "Release the lies to the sea.",
                    Trust = 0, Leaning = Principle.MemoryVsRenewal, LeaningDelta = -1,
                    Projection = "Likely: calmer islanders, and a few who no longer know why they are grieving (65%).",
                    Reactions = Voices(
                        "Gone, and the evidence of who lied went with them. I hope we're right.",
                        "I've broken the keepers' oath. I'll go and tell them myself.",
                        "Some lies kept people alive. I hope none of those went out with the tide.",
                        "The sea can have them. I'm keeping the true ones closer.",
                        "Cleaner records. Less to argue about. I notice I'm relieved, and I don't trust it.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "find out which echo is the lie, and who planted it" },
                { CharacterId.Orren, "keep the promise the keepers made to preserve everything" },
                { CharacterId.Kest, "find the memory they lent the archive years ago" },
                { CharacterId.Nhal, "find out whether the archive holds the rest of the voice they keep" },
                { CharacterId.Iven, "measure how much harm the false echoes are doing" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.SaltArchive, new[]
                    {
                        "A salt crust that repeats one sentence in two voices that disagree.",
                        "A lamp left burning at the low-tide mark, as if for someone expected back.",
                        "A ledger of who has 'borrowed' a memory from the archive. Some never returned them.",
                        "An echo of a warning, cut off mid-word.",
                        "A child's name written in salt, then written again, differently."
                    }
                }
            }
        };

        public static readonly MissionTemplate CoastAboveTheSky = new MissionTemplate
        {
            Id = "coast-above-the-sky",
            Title = "The Coast Above the Sky",
            Summary = "A drifting settlement is floating toward an unreachable region. Guide it to stable ground, and decide what to do about the guide everyone trusts.",
            EvidenceObjective = "Learn who the trusted guide really is",
            Domains = new[] { DomainId.StairSea },
            Verbs = new[] { GameplayVerb.Cross, GameplayVerb.Evade, GameplayVerb.Negotiate, GameplayVerb.Investigate },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.TwoPointFiveD },
            Beats = new[] { ModuleKind.DriftIslands, ModuleKind.Trial25D, ModuleKind.Gap, ModuleKind.Altar },
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Let the guide keep the role the settlement needs.", PositionB = "Tell the guide who they were before they were forgotten." },
                new Conflict { Principle = Principle.LoyaltyVsConscience, PositionA = "Stand by the guide everyone trusts.", PositionB = "Tell the settlement the guide has been steering under a borrowed name." },
                new Conflict { Principle = Principle.FateVsFreeWill, PositionA = "Steer the settlement to the safest ground, whether they agree or not.", PositionB = "Show them the routes and let them choose, even the dangerous one." },
                new Conflict { Principle = Principle.SacrificeVsConsent, PositionA = "Let the guide stay behind to anchor the settlement.", PositionB = "Ask the settlement who will anchor it instead." },
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Tell the settlement everything about its guide.", PositionB = "Spare the guide, who did nothing but keep them alive." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.GuideWasForgotten },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "tell-all", Label = "Tell the settlement who the guide was", Description = "Their trust was given to a role. Let them decide whether to give it to the person.",
                    Trust = -1, Leaning = Principle.DevotionVsIdentity, LeaningDelta = -1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: the settlement splits over the guide, then mostly reunites (55%).",
                    Reactions = Voices(
                        "They deserve to know who's steering, even if it costs the guide everything.",
                        "We'll stand beside the guide when they hear it. Someone should.",
                        "I just watched someone lose the role that kept them afloat. I need a minute.",
                        "They'll remember the guide's name now. Both names.",
                        "Survival odds drop slightly. Something else rises that I don't have a word for.")
                },
                new Consequence
                {
                    Id = "keep-role", Label = "Let the guide keep the role", Description = "Bring the settlement home and say nothing about the borrowed name.",
                    Trust = 0, Leaning = Principle.DevotionVsIdentity, LeaningDelta = 1,
                    Projection = "Likely: everyone reaches stable ground, and the guide's first name is lost (80%).",
                    Reactions = Voices(
                        "We're protecting a lie because it works. I'm writing that down so I can't forget we did it.",
                        "They promised to guide, and they guided. Some promises are bigger than names.",
                        "I understand why. I understand it far too well.",
                        "Their first name will float away now. I'll remember it, if no one else does.",
                        "Highest survival probability. I'm learning that isn't the only number.")
                },
                new Consequence
                {
                    Id = "ask-guide", Label = "Ask the guide what they want", Description = "Give the choice to the person the role has been hiding.",
                    Trust = 1, Leaning = Principle.SacrificeVsConsent, LeaningDelta = -1,
                    Projection = "Unknown: the guide's answer is outside anything I can see.",
                    Reactions = Voices(
                        "The guide decides what to do with their own truth. That's the first fair thing this sky has seen.",
                        "Their life, their vow to make. I should have been asked, once.",
                        "Someone asked them who they are. Nobody ever asks that. Thank you.",
                        "They remembered their name the moment we asked. Listen to them.",
                        "My sight didn't include asking. I'm adding it.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "find out why the settlement's records of its guide begin only ten years ago" },
                { CharacterId.Orren, "bring the settlement to stable ground, as he promised its elders" },
                { CharacterId.Kest, "find out whether the guide is doing what Kest does, and whether it is working" },
                { CharacterId.Nhal, "remember the guide's real name before it floats away" },
                { CharacterId.Iven, "plot the one course the settlement survives" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.StairSea, new[]
                    {
                        "A ship's log written upward, the lines climbing off the page.",
                        "A rope tied to nothing, still taut.",
                        "A portrait of the trusted guide, with a different face beneath the paint.",
                        "A list of names that weigh less every year. The guide's first name is at the bottom.",
                        "Footprints in sand on the underside of a cliff."
                    }
                }
            }
        };
    }
}
