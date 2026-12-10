using System;
using System.Collections.Generic;
using System.Linq;

namespace WorldBetweenAnswers
{
    /// <summary>The compiled mission: the six elements of the mission formula plus the beats the world must contain.</summary>
    public sealed class MissionPlan
    {
        public int Seed;
        public MissionTemplate Template;
        public DomainDefinition Domain;
        public CharacterDefinition Protagonist;
        public CharacterDefinition Companion;

        // The mission formula (section 8 of the bible).
        public string WorldLaw => Domain.Law;                        // 1. a world with a specific law
        public string Want;                                          // 2. a character who wants something
        public Conflict Conflict;                                    // 3. a conflict between defensible beliefs
        public GameplayVerb Verb;                                    // 4. a gameplay verb
        public Revelation Revelation;                                // 5. a revelation
        public Consequence[] Consequences => Template.Consequences;   // 6. consequences

        public readonly List<Beat> Beats = new List<Beat>();
        public int CluesRequired;
        /// <summary>For the finale: the domains whose Counterproofs are set down before the Measure.</summary>
        public readonly List<DomainId> CounterproofDomains = new List<DomainId>();
        public readonly List<string> Report = new List<string>();
    }

    /// <summary>
    /// Assembles authored story components into a coherent mission from the seed and the story state.
    /// It never invents story. It chooses among valid combinations and enforces the bible's rules:
    /// no revelation before its prerequisites can be learned, no conflict unrelated to the
    /// protagonist's arc, no gameplay verb the world or the protagonist cannot support, and the main
    /// storyline always takes priority once its next beat is reachable.
    /// </summary>
    public static class NarrativeCompiler
    {
        static readonly GameplayVerb[] UniversalVerbs = { GameplayVerb.Investigate, GameplayVerb.Cross };

        sealed class Candidate
        {
            public MissionTemplate Template;
            public DomainDefinition Domain;
            public CharacterDefinition Protagonist;
            public List<GameplayVerb> Verbs;
            public List<Conflict> Conflicts;
            public List<Revelation> Revelations;
        }

        public static MissionPlan Compile(int seed, StoryState story, CharacterId? forcedProtagonist = null, DomainId? forcedDomain = null)
        {
            var rng = new DeterministicRandom(seed).Fork("narrative");
            var rejected = new List<string>();
            var candidates = new List<Candidate>();

            foreach (var template in StoryCanon.Templates)
            {
                if (!TemplateAvailable(template, story, rejected)) continue;

                foreach (var domainId in template.Domains)
                {
                    // Main-story beats ignore the domain filter: the story decides where they happen.
                    if (forcedDomain.HasValue && forcedDomain.Value != domainId && template.Priority == 0) continue;
                    var domain = DomainLibrary.Get(domainId);

                    var missingModes = template.RequiredCameraModes.Where(m => !domain.SupportsCamera(m)).ToList();
                    if (missingModes.Count > 0)
                    {
                        rejected.Add($"{template.Title} in {domain.Name}: the domain has no {string.Join("/", missingModes.Select(m => m.Label()))} spaces");
                        continue;
                    }

                    var revelations = ReachableRevelations(template, domainId, story);
                    if (revelations.Count == 0)
                    {
                        rejected.Add($"{template.Title} in {domain.Name}: no revelation can be reached in a valid order");
                        continue;
                    }

                    foreach (var character in CharacterLibrary.All)
                    {
                        if (forcedProtagonist.HasValue && forcedProtagonist.Value != character.Id) continue;
                        if (!CharacterLibrary.IsUnlocked(character, story))
                        {
                            rejected.Add($"{character.Name} is not available yet: {character.UnlockHint}");
                            continue;
                        }

                        var verbs = template.Verbs
                            .Where(v => domain.SupportedVerbs.Contains(v) && (character.SignatureVerbs.Contains(v) || UniversalVerbs.Contains(v)))
                            .ToList();
                        if (verbs.Count == 0)
                        {
                            rejected.Add($"{template.Title} with {character.Name} in {domain.Name}: no gameplay verb both the world and the protagonist support");
                            continue;
                        }

                        var conflicts = template.Conflicts.Where(c => character.ArcTensions.Contains(c.Principle)).ToList();
                        if (conflicts.Count == 0)
                        {
                            rejected.Add($"{template.Title} with {character.Name}: no conflict touches their arc, so their weakness would be a gimmick");
                            continue;
                        }

                        candidates.Add(new Candidate
                        {
                            Template = template,
                            Domain = domain,
                            Protagonist = character,
                            Verbs = verbs,
                            Conflicts = conflicts,
                            Revelations = revelations
                        });
                    }
                }
            }

            if (candidates.Count == 0)
                throw new InvalidOperationException("The narrative compiler found no valid mission for this story state and these overrides.\n" + string.Join("\n", rejected.Distinct()));

            // The backbone moves forward first: if a main-story beat is reachable, only it is offered.
            int topPriority = candidates.Max(c => c.Template.Priority);
            int beforeFilter = candidates.Count;
            candidates = candidates.Where(c => c.Template.Priority == topPriority).ToList();
            if (candidates.Count < beforeFilter)
                rejected.Add($"{beforeFilter - candidates.Count} regular expeditions set aside: the main story's next beat is ready.");

            int pickIndex = rng.Range(0, candidates.Count);
            var pick = candidates[pickIndex];

            var plan = new MissionPlan
            {
                Seed = seed,
                Template = pick.Template,
                Domain = pick.Domain,
                Protagonist = pick.Protagonist,
                Companion = ChooseCompanion(pick.Protagonist, story, rng),
                Want = pick.Template.Wants[pick.Protagonist.Id]
            };

            // Prefer the protagonist's signature verb so that their ability carries the mission.
            var signature = pick.Verbs.Where(v => pick.Protagonist.SignatureVerbs.Contains(v)).ToList();
            plan.Verb = signature.Count > 0 ? rng.Pick(signature) : rng.Pick(pick.Verbs);
            plan.Conflict = rng.Pick(pick.Conflicts);
            plan.Revelation = ChooseRevelation(pick.Revelations, story, rng);

            string routeNote = BuildBeats(plan, story, rng);
            WriteReport(plan, candidates.Count, pickIndex, rejected, routeNote);
            return plan;
        }

        static bool TemplateAvailable(MissionTemplate template, StoryState story, List<string> rejected)
        {
            var missingFacts = template.Requires.Where(f => !story.Knows(f)).ToList();
            if (missingFacts.Count > 0)
            {
                rejected.Add($"{template.Title}: the story must first learn {string.Join(", ", missingFacts)}");
                return false;
            }
            if (template.RetiredBy.Any(story.Knows))
                return false;
            if (story.DomainsResolved.Count < template.MinDomainsResolved)
            {
                rejected.Add($"{template.Title}: needs {template.MinDomainsResolved} changed domains, the story has {story.DomainsResolved.Count}");
                return false;
            }
            return true;
        }

        /// <summary>The companion is usually the protagonist's rival, so that their values collide on every expedition.</summary>
        static CharacterDefinition ChooseCompanion(CharacterDefinition protagonist, StoryState story, DeterministicRandom rng)
        {
            var available = CharacterLibrary.All
                .Where(c => c.Id != protagonist.Id && CharacterLibrary.IsUnlocked(c, story))
                .ToList();
            var rival = available.FirstOrDefault(c => c.Id == protagonist.Rival);
            if (rival != null && rng.Chance(0.5f)) return rival;
            return rng.Pick(available);
        }

        static string BuildBeats(MissionPlan plan, StoryState story, DeterministicRandom rng)
        {
            var template = plan.Template;
            string note = null;

            if (template.IsFinale)
            {
                plan.CluesRequired = 0;
                plan.CounterproofDomains.AddRange(story.DomainsResolved.Take(5));
                foreach (var kind in template.Beats) plan.Beats.Add(new Beat(kind));
                return $"[finale] {plan.CounterproofDomains.Count} Counterproofs will be set down before the Measure.";
            }

            plan.CluesRequired = rng.Range(template.MinClues, template.MaxClues + 1);

            if (template.ConvergenceRoute)
            {
                // All routes lead to the same destination: cross an echo of every domain the player changed.
                var echoes = new List<DomainId>(story.DomainsResolved);
                rng.Shuffle(echoes);
                foreach (var domain in echoes.Take(4))
                    plan.Beats.Add(new Beat(DomainLibrary.Get(domain).SignatureModule, domain));
                plan.Beats.Add(new Beat(ModuleKind.Altar));
                note = $"[convergence] The route crosses echoes of {string.Join(", ", echoes.Take(4).Select(d => DomainLibrary.Get(d).Name))}.";
            }
            else
            {
                foreach (var kind in template.Beats) plan.Beats.Add(new Beat(kind));
            }

            // Constraint: a revelation may not arrive before the player can have learned what it depends on.
            int altarIndex = plan.Beats.FindIndex(b => b.Kind == ModuleKind.Altar);
            bool needsQuiet = plan.Revelation.Requires.Contains(StoryFact.QuietObserved) && !story.Knows(StoryFact.QuietObserved);
            if (needsQuiet)
            {
                plan.Beats.Insert(altarIndex, new Beat(ModuleKind.QuietField));
                note = (note == null ? "" : note + " ") + "[constraint] The revelation depends on witnessing the Quiet, so a Quiet field is routed in before the choice.";
            }
            else if (rng.Chance(0.35f))
            {
                plan.Beats.Insert(rng.Range(0, altarIndex + 1), new Beat(ModuleKind.QuietField));
                note = (note == null ? "" : note + " ") + "[variation] The Quiet has reached part of this route.";
            }
            return note;
        }

        static List<Revelation> ReachableRevelations(MissionTemplate template, DomainId domain, StoryState story)
        {
            var available = new HashSet<StoryFact>(story.Facts);
            available.UnionWith(template.GuaranteedFacts);
            if (!template.IsFinale) available.Add(StoryFact.QuietObserved); // the compiler can always route an expedition through the Quiet

            var reachable = template.Revelations
                .Where(r => (!r.Domain.HasValue || r.Domain.Value == domain) && r.Requires.All(available.Contains))
                .ToList();
            var fresh = reachable.Where(r => !story.HasRevealed(r.Id)).ToList();
            if (fresh.Count > 0) return fresh;

            // Local truths can be rediscovered in new circumstances; main story beats cannot.
            return reachable.Where(r => !r.IsBackbone).ToList();
        }

        static Revelation ChooseRevelation(List<Revelation> options, StoryState story, DeterministicRandom rng)
        {
            var major = options.FirstOrDefault(r => r.IsMajor);
            if (major != null) return major;
            var progress = options.FirstOrDefault(r => r.Grants.Any(g => !story.Knows(g)));
            return progress ?? rng.Pick(options);
        }

        static void WriteReport(MissionPlan plan, int candidateCount, int pickIndex, List<string> rejected, string routeNote)
        {
            var r = plan.Report;
            r.Add($"Seed {plan.Seed}: {candidateCount} valid mission/world/protagonist combinations; picked #{pickIndex + 1}.");
            r.Add($"Mission: {plan.Template.Title}. Companion: {plan.Companion.Name}.");
            r.Add($"1. World law: {plan.Domain.Name}. {plan.WorldLaw}");
            r.Add($"2. Want: {plan.Protagonist.Name} wants to {plan.Want}.");
            r.Add($"3. Conflict ({plan.Conflict.Principle.Label()}): \"{plan.Conflict.PositionA}\" / \"{plan.Conflict.PositionB}\"");
            r.Add($"4. Verb: {plan.Verb}");
            r.Add($"5. Revelation: {plan.Revelation.Title} (requires {string.Join(", ", plan.Revelation.Requires)})");
            r.Add($"6. Consequences: {string.Join(" | ", plan.Consequences.Select(c => c.Label))}");
            r.Add($"Beats: {string.Join(" > ", plan.Beats)}. Evidence required: {plan.CluesRequired}.");
            if (routeNote != null) r.Add(routeNote);
            var distinct = rejected.Distinct().ToList();
            if (distinct.Count > 0)
            {
                r.Add("Set aside:");
                r.AddRange(distinct.Select(x => "  - " + x));
            }
        }
    }
}
