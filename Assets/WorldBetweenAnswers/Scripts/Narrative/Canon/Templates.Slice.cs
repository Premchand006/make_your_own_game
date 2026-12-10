using System.Collections.Generic;

namespace WorldBetweenAnswers
{
    /// <summary>The three mission structures of the original vertical slice, extended to all five protagonists.</summary>
    public static partial class StoryCanon
    {
        public static readonly MissionTemplate RecoverCounterproof = new MissionTemplate
        {
            Id = "recover-counterproof",
            Title = "Recover a Counterproof",
            Summary = "Find the evidence that proves a single official account is not enough.",
            EvidenceObjective = "Gather what the official account leaves out",
            Domains = new[]
            {
                DomainId.BellForest, DomainId.HouseOfSecondDoors, DomainId.CityThatBorrowsDawn,
                DomainId.OrchardOfAlmosts, DomainId.SaltArchive, DomainId.StairSea
            },
            Verbs = new[] { GameplayVerb.Investigate, GameplayVerb.Cross, GameplayVerb.Bind, GameplayVerb.Reconstruct, GameplayVerb.Evade },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.FirstPerson },
            Beats = new[] { ModuleKind.Gap, ModuleKind.InvestigationRoom, ModuleKind.Altar },
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Make the evidence public: the settlement is living inside a convenient lie.", PositionB = "Protect the witness: the evidence names someone who would not survive being named." },
                new Conflict { Principle = Principle.JusticeVsRevenge, PositionA = "Name the people who rewrote the account.", PositionB = "Repair the account without handing anyone a target." },
                new Conflict { Principle = Principle.LoyaltyVsConscience, PositionA = "Stand with the companion who asked you to keep this quiet.", PositionB = "Challenge them: their silence is becoming complicity." },
                new Conflict { Principle = Principle.DutyVsCompassion, PositionA = "Deliver the evidence to the wardens, as you were charged to.", PositionB = "Give it first to the family it will wound, and let them prepare." },
                new Conflict { Principle = Principle.OrderVsFreedom, PositionA = "Keep the official account: it is the only thing holding the settlement together.", PositionB = "Break it open: a peace that forbids questions is not peace." },
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Keep the role the settlement trusts you in, and say nothing.", PositionB = "Step out of the role and speak as yourself." }
            },
            Revelations = new[]
            {
                RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen,
                RevelationCanon.OathBrokenForSomeone, RevelationCanon.DoorClosedFromInside, RevelationCanon.BlameWasAssigned,
                RevelationCanon.PrunedBranches, RevelationCanon.GuideWasForgotten
            },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "reveal", Label = "Reveal the full account", Description = "Read the Counterproof aloud where everyone can hear it.",
                    Trust = -1, Leaning = Principle.TruthVsMercy, LeaningDelta = 1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: the settlement fractures for a season, then rebuilds around the fuller account (about 60%).",
                    Reactions = Voices(
                        "There. It's true and it's out, and I can't control what they do with it. I'm learning to say that part out loud.",
                        "Then we stand next to it when they do. Telling the truth isn't the hard part. Staying for what comes after is.",
                        "Everyone heard the same words. Let's see how many different stories they walk away with.",
                        "Now it can be remembered properly. Even the part that hurts.",
                        "I saw three ways this ends badly. I also saw a fourth I can't explain. Let's hope for that one.")
                },
                new Consequence
                {
                    Id = "consent", Label = "Give it to the witness", Description = "Let the person it most endangers decide when, and whether, it is spoken.",
                    Trust = 1, Leaning = Principle.TruthVsMercy, LeaningDelta = -1,
                    Projection = "Uncertain: the witness may never speak (45%), or speak when it matters most (40%).",
                    Reactions = Voices(
                        "It isn't mine to spend. I hate how right that feels.",
                        "A promise made with them instead of for them. That one might actually hold.",
                        "Letting someone choose their own story. I should try that sometime.",
                        "They will carry it either way. At least now they carry it by choice.",
                        "The outcome is less certain. I'm trying to accept that this isn't the same as worse.")
                },
                new Consequence
                {
                    Id = "seal", Label = "Seal it until the Quiet passes", Description = "Hide the Counterproof where only the two of you know to look.",
                    Trust = 0, Leaning = Principle.OrderVsFreedom, LeaningDelta = 1,
                    Projection = "Likely: nothing changes, and nothing breaks (75%).",
                    Reactions = Voices(
                        "This is exactly what the Measure would do. Keep it simple, keep it quiet, keep it safe. Tell me why we're different.",
                        "Waiting can be a vow too. Just make sure it has an end, or it becomes a door nobody opens.",
                        "Hidden where only we know. That's the most honest lie I've ever told.",
                        "Sealed things are still remembered. I'll make sure of it.",
                        "Lowest risk. I know that's what I'd have picked. I'm not sure that's a compliment.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "find out what the official account leaves out, and who decided it should" },
                { CharacterId.Orren, "learn whether the oath he is blamed for breaking was ever his to keep" },
                { CharacterId.Kest, "find out which version of the story each side was told, and whether either is true" },
                { CharacterId.Nhal, "learn whose voice was removed from the official account" },
                { CharacterId.Iven, "prove the official account was the least harmful one, or learn that it wasn't" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.BellForest, new[]
                    {
                        "A ledger page: the bell was silenced on the same night the lower road flooded.",
                        "Rope on the bell-post, cut cleanly. Someone silenced it on purpose, and carefully.",
                        "A child's drawing: a line of people walking up the old road, away from the water.",
                        "Forty-one names scratched into a post. All crossed out. Then, in different ink, uncrossed.",
                        "A warden's note: 'The account is settled. Do not ring the old bell again.'"
                    }
                },
                {
                    DomainId.HouseOfSecondDoors, new[]
                    {
                        "A door-plate with no room behind it. The name on it has been filed away.",
                        "Two portraits of the same family. In the second, one chair is empty and freshly painted.",
                        "An inventory entry: 'one account, superseded'. The original is not attached.",
                        "A letter that begins 'You were right to close the gate' and ends 'I will never forgive you.' Same hand.",
                        "A key that fits no lock in this house. Yet."
                    }
                },
                {
                    DomainId.CityThatBorrowsDawn, new[]
                    {
                        "A tower log: dawn arrived three minutes late every day for a year before the disaster.",
                        "A statue of the engineer blamed for the failure. Someone keeps leaving flowers at its feet.",
                        "A copper plate listing the memories that power the eastern tower. Half the lines have been scraped smooth.",
                        "A child's question chalked on a wall: 'Who decided it was her fault?'",
                        "Maintenance orders, all signed, none carried out."
                    }
                },
                {
                    DomainId.OrchardOfAlmosts, new[]
                    {
                        "A fruit that shows a wedding that never happened. Both families are smiling.",
                        "Pruning shears made of something perfectly smooth and perfectly cold.",
                        "A grafting tag: 'Joined to the branch where they forgave each other.' The branch is gone.",
                        "Two paths carved into the same bark. One has healed over.",
                        "A letter that was never sent, ripening on the vine."
                    }
                },
                {
                    DomainId.SaltArchive, new[]
                    {
                        "A salt crust that repeats one sentence in two voices that disagree.",
                        "A lamp left burning at the low-tide mark, as if for someone expected back.",
                        "A ledger of who has 'borrowed' a memory from the archive. Some never returned them.",
                        "An echo of a warning, cut off mid-word.",
                        "A child's name written in salt, then written again, differently."
                    }
                },
                {
                    DomainId.StairSea, new[]
                    {
                        "A ship's log written upward, the lines climbing off the page.",
                        "A rope tied to nothing, still taut.",
                        "A portrait of the trusted guide, with a different face beneath the paint.",
                        "A list of names that weigh less every year.",
                        "Footprints in sand on the underside of a cliff."
                    }
                }
            }
        };

        public static readonly MissionTemplate RestoreOathPath = new MissionTemplate
        {
            Id = "restore-oath-path",
            Title = "Restore the Oath-Broken Path",
            Summary = "A path broken by a broken oath must be restored, rerouted or renegotiated.",
            EvidenceObjective = "Learn from the bells why the oath was broken",
            Domains = new[] { DomainId.BellForest },
            Verbs = new[] { GameplayVerb.Bind, GameplayVerb.Cross, GameplayVerb.Investigate, GameplayVerb.Negotiate },
            RequiredCameraModes = new[] { CameraMode.ThirdPerson, CameraMode.TwoPointFiveD },
            Beats = new[] { ModuleKind.BellGrove, ModuleKind.Trial25D, ModuleKind.Gap, ModuleKind.Altar },
            MinClues = 2,
            MaxClues = 3,
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.DutyVsCompassion, PositionA = "Restore the path: the upper settlement has been cut off for a season.", PositionB = "Leave it broken: reopening it also reopens the flood-route to the lower settlement." },
                new Conflict { Principle = Principle.SacrificeVsConsent, PositionA = "Bind the path at your own cost and ask no one's permission.", PositionB = "Ask both settlements what they will carry before anything is bound." },
                new Conflict { Principle = Principle.LoyaltyVsConscience, PositionA = "Keep faith with the oath-keepers' account of why the path fell.", PositionB = "Challenge it: the bells say the oath was broken for a reason they never mention." },
                new Conflict { Principle = Principle.MemoryVsRenewal, PositionA = "Rebuild the old path, footsteps and all.", PositionB = "Let the old path go and make a new one." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.OathBrokenForSomeone },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "restore", Label = "Bind the path whole again", Description = "Make the old path whole and permanent, exactly as it was.",
                    Trust = -1, Leaning = Principle.DutyVsCompassion, LeaningDelta = 1, Risky = true,
                    Projection = "Likely: the upper village thrives; the lower road floods again within a decade (65%).",
                    Reactions = Voices(
                        "Exactly as it was. That's the part that worries me. 'As it was' is what the Quiet keeps offering.",
                        "It holds. I know what it cost the last time a path like this held. I'm choosing to know it.",
                        "Exactly as it was. Everyone gets their old story back. Lucky them.",
                        "Old paths keep old footsteps. I hope they keep the ones who didn't make it, too.",
                        "The flood-route reopens. The odds of another flood are high. I'm saying it now so no one says I didn't.")
                },
                new Consequence
                {
                    Id = "reroute", Label = "Reroute it around the lower settlement", Description = "Bind a new path that serves the upper village without reopening the flood-route.",
                    Trust = 1, Leaning = Principle.DutyVsCompassion, LeaningDelta = -1,
                    Projection = "Likely: both settlements stay safe, and the old route is forgotten within a generation (70%).",
                    Reactions = Voices(
                        "A new road with an honest map. I can live with that, if we write down why it bends.",
                        "A vow that bends instead of breaking. I didn't think I knew how to make one.",
                        "A path that bends to fit both sides. I'm good at those. Usually they hold.",
                        "The old road will be forgotten. I'll walk it once more before it is.",
                        "Best expected outcome I can see. I'll admit it wasn't the one I would have chosen.")
                },
                new Consequence
                {
                    Id = "renegotiate", Label = "Call both settlements to renegotiate the oath", Description = "Leave the path unbound until the people it affects set the terms.",
                    Trust = 1, Leaning = Principle.SacrificeVsConsent, LeaningDelta = -1, Grants = new[] { StoryFact.LocalTruthRestored },
                    Projection = "Unpredictable: too many voices to model; no outcome is above 30%.",
                    Reactions = Voices(
                        "They'll argue for weeks. Good. Arguing means nobody is deciding for them.",
                        "The oath was never mine alone. I should have asked them the first time.",
                        "Real negotiations, with everyone hearing the same terms. Terrifying.",
                        "They'll have to remember who the oath was for. That's a start.",
                        "I can't predict how this ends. That used to frighten me more than it does.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "map the path the Measure erased before everyone remembers it the same way" },
                { CharacterId.Orren, "repair a path that was broken by a broken oath" },
                { CharacterId.Kest, "convince both settlements the path belongs to them, without lying this time" },
                { CharacterId.Nhal, "find out who was on the lower road on the night of the flood" },
                { CharacterId.Iven, "rebuild the path with the lowest chance of anyone drowning" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.BellForest, new[]
                    {
                        "A rubbing from the oath-stone: 'The path stays whole while the bell is kept.'",
                        "Flood marks on the lower stones, higher than anyone in the upper village admits.",
                        "A second, newer oath scratched beneath the first, in a hand that was shaking.",
                        "This bell is not cracked. It is tuned to a promise nobody remembers making.",
                        "A tally of crossings on the night of the flood. The last forty came up from the lower road."
                    }
                }
            }
        };

        public static readonly MissionTemplate RoomThatRemembersNothing = new MissionTemplate
        {
            Id = "room-remembers-nothing",
            Title = "The Room That Remembers Nothing",
            Summary = "A room erased from history can be restored only through a sequence of imperfect memories.",
            EvidenceObjective = "Reconstruct the room from imperfect memories",
            Domains = new[] { DomainId.HouseOfSecondDoors },
            Verbs = new[] { GameplayVerb.Reconstruct, GameplayVerb.Investigate, GameplayVerb.Negotiate, GameplayVerb.Cross },
            RequiredCameraModes = new[] { CameraMode.FirstPerson, CameraMode.TwoPointFiveD },
            Beats = new[] { ModuleKind.Trial25D, ModuleKind.InvestigationRoom, ModuleKind.Altar },
            MinClues = 3,
            MaxClues = 4,
            FactsOnAllClues = new[] { StoryFact.EchoReconstructed },
            Conflicts = new[]
            {
                new Conflict { Principle = Principle.MemoryVsRenewal, PositionA = "Restore the room: the person erased with it deserves to have existed.", PositionB = "Let it stay quiet: the people who survived asked to forget." },
                new Conflict { Principle = Principle.TruthVsMercy, PositionA = "Tell the household exactly what was taken, and at whose request.", PositionB = "Return the room without saying who asked for it to go." },
                new Conflict { Principle = Principle.SacrificeVsConsent, PositionA = "Restore it now, before the Quiet seals the door for good.", PositionB = "Wait until the household agrees, even if the door closes first." },
                new Conflict { Principle = Principle.DevotionVsIdentity, PositionA = "Keep honouring the household's wish, as you were asked.", PositionB = "Remember that the person in the room was more than the household's grief." }
            },
            Revelations = new[] { RevelationCanon.MeasureWasRight, RevelationCanon.QuietIsChosen, RevelationCanon.RoomWasGivenAway },
            Consequences = new[]
            {
                new Consequence
                {
                    Id = "restore-room", Label = "Restore the room and the voice in it", Description = "Let the room return whole, with everyone who remembered it differently.",
                    Trust = 0, Leaning = Principle.MemoryVsRenewal, LeaningDelta = 1, Grants = new[] { StoryFact.LocalTruthRestored }, Risky = true,
                    Projection = "Likely: a hard year for the household, then a steadier one (55%).",
                    Reactions = Voices(
                        "Whoever lived here gets their own account back. Messy, contradicted, theirs.",
                        "The household will have to live beside it now. I hope we left them room to.",
                        "Everyone who remembered it differently is back. That's going to be a loud dinner.",
                        "Whoever it was, they get to be more than a memory now. More than mine.",
                        "Distress in the household will rise sharply. Then, I think, it will fall lower than before. I'm not certain.")
                },
                new Consequence
                {
                    Id = "let-fade", Label = "Let the echo fade", Description = "Honour the request that removed it, and mark the door so no one forgets that something was here.",
                    Trust = 1, Leaning = Principle.MemoryVsRenewal, LeaningDelta = -1,
                    Projection = "Likely: the household stays calm, and the question stays unasked (80%).",
                    Reactions = Voices(
                        "We're choosing the silence this time. At least we're choosing it out loud.",
                        "Respecting what they asked for isn't the same as agreeing with it. I keep learning that.",
                        "Sometimes leaving is the kindest role. I'd know.",
                        "Letting go isn't forgetting. I have to keep telling myself that.",
                        "This is what the Measure would have chosen. I'm trying to work out whether that makes it wrong.")
                },
                new Consequence
                {
                    Id = "keep-fragment", Label = "Keep one fragment, release the rest", Description = "Preserve a single true memory and let the room itself go.",
                    Trust = 1, Leaning = Principle.MemoryVsRenewal, LeaningDelta = 0,
                    Projection = "Likely: a quiet grief that the household chooses to keep (70%).",
                    Reactions = Voices(
                        "One true thing instead of a perfect copy. That might be the only honest archive there is.",
                        "Something kept, and something released. That's a promise I could keep.",
                        "One true thing. Small enough to carry, real enough to matter.",
                        "One fragment. I know what it is to live with only one. It can be enough, if it's chosen.",
                        "A middle path. My sight says it's stable. My sight has been wrong about middle paths before.")
                }
            },
            Wants = new Dictionary<CharacterId, string>
            {
                { CharacterId.Veyra, "find the witness whose testimony was taken along with the room" },
                { CharacterId.Orren, "learn who asked for the room to be removed, and what they were promised in return" },
                { CharacterId.Kest, "learn which role the household asked the Measure to remove, and who used to play it" },
                { CharacterId.Nhal, "hear the voice in the room again, and learn whose it is" },
                { CharacterId.Iven, "learn whether removing the room actually reduced the household's suffering" }
            },
            ClueTexts = new Dictionary<DomainId, string[]>
            {
                {
                    DomainId.HouseOfSecondDoors, new[]
                    {
                        "A voice in the plaster: 'Don't let them make it simpler than it was.'",
                        "The outline of a bed on the floorboards, where sunlight never reached.",
                        "A guest book. One page is blank, but the pages on either side are worn as if it was read often.",
                        "A request, signed by the whole household: 'Please take the room. Please take all of it.'",
                        "A child's height marks on a door frame. They stop, then continue in a different hand."
                    }
                }
            }
        };
    }
}
