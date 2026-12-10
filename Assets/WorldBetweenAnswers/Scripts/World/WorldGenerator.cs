using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WorldBetweenAnswers
{
    public sealed class GeneratedWorld
    {
        public GameObject Root;
        public readonly List<LevelModule> Modules = new List<LevelModule>();
        public readonly List<Hop> Hops = new List<Hop>();
        public readonly List<ClueSpot> ClueSpots = new List<ClueSpot>();
        public readonly List<CameraZone> Zones = new List<CameraZone>();
        public readonly List<string> Log = new List<string>();
        public Vector3 Spawn;
        public float MinY = float.MaxValue;
        public int CluesPlaced;
        public CounterproofAltar Altar;
        public ArenaDirector Arena;

        readonly Dictionary<DomainId, MaterialPalette> _palettes;
        int _nextGroup;

        public GeneratedWorld(Dictionary<DomainId, MaterialPalette> palettes) => _palettes = palettes;

        /// <summary>The palette of the mission's own domain.</summary>
        public MaterialPalette Palette { get; set; }

        public MaterialPalette PaletteFor(DomainDefinition domain)
        {
            if (!_palettes.TryGetValue(domain.Id, out var palette))
            {
                palette = new MaterialPalette(domain);
                _palettes[domain.Id] = palette;
            }
            return palette;
        }

        public int NextClueGroup() => _nextGroup++;

        public void NoteFloor(float y)
        {
            if (y < MinY) MinY = y;
        }

        public bool Has(ModuleKind kind) => Modules.Any(m => m.Kind == kind);
    }

    /// <summary>
    /// Deterministic world generator. It turns a MissionPlan into a route of authored modules,
    /// places the evidence, then hands the result to the RouteValidator. A rejected layout is
    /// discarded and rebuilt from the next sub-seed, so a given seed always yields the same
    /// accepted world.
    /// </summary>
    public static class WorldGenerator
    {
        const int MaxAttempts = 8;

        public static GeneratedWorld Generate(MissionPlan plan, StoryState story, PlayerCapabilities capabilities)
        {
            var log = new List<string>();
            var palettes = new Dictionary<DomainId, MaterialPalette>();

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                bool conservative = attempt == MaxAttempts - 1;
                var rng = new DeterministicRandom(plan.Seed).Fork("world/attempt-" + attempt);
                var world = Build(plan, rng, palettes, conservative);
                var result = RouteValidator.Validate(world, plan, story, capabilities);

                if (result.Ok)
                {
                    log.Add($"Attempt {attempt + 1}: route accepted{(conservative ? " (conservative layout)" : "")}.");
                    log.AddRange(result.Passed.Select(p => "  [ok] " + p));
                    log.Add("Route: " + string.Join(" > ", world.Modules.Select(m => m.Kind)));
                    log.AddRange(world.Modules.Select(m => $"  {m.Index:00} {m.Kind} ({DomainLibrary.Get(m.Domain).Name}): {m.Summary}"));
                    world.Log.InsertRange(0, log);
                    return world;
                }

                log.Add($"Attempt {attempt + 1}: rejected by the level validator.");
                log.AddRange(result.Issues.Select(i => "  [x] " + i));
                world.Root.SetActive(false);
                UnityEngine.Object.Destroy(world.Root);
            }

            throw new InvalidOperationException($"No valid route for seed {plan.Seed} after {MaxAttempts} attempts.\n" + string.Join("\n", log));
        }

        static GeneratedWorld Build(MissionPlan plan, DeterministicRandom rng, Dictionary<DomainId, MaterialPalette> palettes, bool conservative)
        {
            var world = new GeneratedWorld(palettes) { Root = new GameObject($"World (seed {plan.Seed})") };
            world.Palette = world.PaletteFor(plan.Domain);
            var sequence = ComposeSequence(plan, rng.Fork("sequence"));
            var cursor = Vector3.zero;

            for (int i = 0; i < sequence.Count; i++)
            {
                var beat = sequence[i];
                var domain = DomainLibrary.Get(beat.Domain ?? plan.Domain.Id);
                var go = new GameObject($"{i:00} {beat}");
                go.transform.SetParent(world.Root.transform, false);
                var module = go.AddComponent<LevelModule>();
                module.Kind = beat.Kind;
                module.Domain = domain.Id;
                module.Index = i;
                module.Entry = cursor;

                var context = new ModuleContext
                {
                    Module = module,
                    World = world,
                    Plan = plan,
                    Domain = domain,
                    Palette = world.PaletteFor(domain),
                    Rng = rng.Fork($"module-{i}-{beat.Kind}"),
                    Entry = cursor,
                    Conservative = conservative
                };
                ModuleRecipes.Build(context);

                module.Exit = context.Exit;
                module.SafePoint = context.SafePoint;
                world.Modules.Add(module);
                world.NoteFloor(cursor.y);
                AddCheckpoint(module);
                cursor = context.Exit;
            }

            world.Spawn = world.Modules[0].SafePoint;
            PlaceEvidence(world, plan, rng.Fork("evidence"));
            return world;
        }

        /// <summary>Start, then each beat of the mission with 0-2 fillers from that beat's domain before it.</summary>
        static List<Beat> ComposeSequence(MissionPlan plan, DeterministicRandom rng)
        {
            var sequence = new List<Beat> { new Beat(ModuleKind.Start) };
            if (plan.Template.IsFinale)
            {
                sequence.AddRange(plan.Beats);
                return sequence;
            }

            foreach (var beat in plan.Beats)
            {
                var domain = DomainLibrary.Get(beat.Domain ?? plan.Domain.Id);
                int fillerCount = rng.Range(0, beat.Kind == ModuleKind.Altar || plan.Template.ConvergenceRoute ? 2 : 3);
                for (int i = 0; i < fillerCount; i++)
                {
                    var filler = rng.Pick(domain.Fillers);
                    if (filler == ModuleKind.BellGrove && (sequence.Any(b => b.Kind == ModuleKind.BellGrove) || plan.Beats.Any(b => b.Kind == ModuleKind.BellGrove)))
                        filler = ModuleKind.Steps;
                    sequence.Add(new Beat(filler, beat.Domain));
                }
                sequence.Add(beat);
            }
            return sequence;
        }

        static void AddCheckpoint(LevelModule module)
        {
            var go = new GameObject("Checkpoint");
            go.transform.SetParent(module.transform, false);
            var checkpoint = go.AddComponent<Checkpoint>();
            checkpoint.Module = module;
            checkpoint.SafePoint = module.SafePoint;
            checkpoint.Area = new Bounds(module.SafePoint + Vector3.up * 1.5f, new Vector3(5f, 3f, 5f));
        }

        static void PlaceEvidence(GeneratedWorld world, MissionPlan plan, DeterministicRandom rng)
        {
            if (plan.CluesRequired <= 0) return;

            // Spots that share a group are alternative versions of one place: treat each group as one slot.
            var slots = world.ClueSpots
                .GroupBy(s => s.Group < 0 ? $"single-{world.ClueSpots.IndexOf(s)}" : $"group-{s.Group}")
                .Select(g => g.ToList())
                .ToList();
            rng.Shuffle(slots);

            var texts = new List<string>(plan.Template.ClueTexts.TryGetValue(plan.Domain.Id, out var authored) ? authored : new[] { "A record that contradicts the official account." });
            rng.Shuffle(texts);

            // One piece of evidence is reachable only through the protagonist's own ability.
            var gatedSlot = slots.FirstOrDefault(s => s.Count == 1 && s[0].Kind == ClueSpotKind.Surface && !s[0].Unstable);

            int placed = 0;
            var chosen = new List<List<ClueSpot>>();
            if (gatedSlot != null) chosen.Add(gatedSlot);
            chosen.AddRange(slots.Where(s => s != gatedSlot));

            foreach (var slot in chosen)
            {
                if (placed >= plan.CluesRequired) break;
                string id = $"evidence-{placed + 1}";
                for (int v = 0; v < slot.Count; v++)
                {
                    var spot = slot[v];
                    // Each version of a grouped place holds its own account of the same piece of evidence.
                    string text = texts[(placed + v * 2) % texts.Count];
                    if (spot.Kind == ClueSpotKind.Bell)
                    {
                        spot.Bell.AttachClue(id, text);
                        continue;
                    }
                    var clue = Clue.Create(spot, id, text, world.PaletteFor(DomainLibrary.Get(world.Modules[spot.ModuleIndex].Domain)));
                    if (slot == gatedSlot) GateWithAbility(clue, plan.Protagonist.Ability, world.Palette);
                }
                placed++;
            }
            world.CluesPlaced = placed;
            if (gatedSlot != null && placed > 0)
                world.Log.Add($"One piece of evidence is gated behind {plan.Protagonist.AbilityName}.");

            // Where the Quiet has advanced, every bell that is not hiding evidence sounds the same note.
            var bells = world.ClueSpots.Where(s => s.Kind == ClueSpotKind.Bell).Select(s => s.Bell).ToList();
            if (bells.Count > 0 && world.Has(ModuleKind.QuietField))
            {
                float unison = bells[0].Frequency;
                foreach (var bell in bells.Where(b => !b.HoldsEvidence)) bell.Frequency = unison;
                world.Log.Add("The Quiet has tuned the grove's honest bells to a single note. Only the evidence bells still differ.");
            }
        }

        static void GateWithAbility(Clue clue, AbilityKind ability, MaterialPalette palette)
        {
            switch (ability)
            {
                case AbilityKind.AbsenceReading:
                    clue.Lock("Something should be here. Only the shape of its absence remains. Use Absence Reading [F].");
                    Geo.Box(clue.transform.parent, "Shape of an Absence", clue.transform.position - Vector3.up * 0.035f, new Vector3(0.5f, 0.01f, 0.36f), palette.Void, collider: false);
                    clue.gameObject.AddComponent<AbsenceTrace>().Configure(permanent: true, hideColliders: false, linkedClue: clue);
                    break;

                case AbilityKind.EchoReconstruction:
                {
                    clue.Lock("A voice lingers here, repeating something no one wrote down. Use Echo Reconstruction [F] to hear it.");
                    var trace = clue.gameObject.AddComponent<AbsenceTrace>();
                    trace.TraceKind = AbilityKind.EchoReconstruction;
                    trace.Configure(permanent: true, hideColliders: false, linkedClue: clue);
                    break;
                }

                case AbilityKind.Binding:
                    clue.gameObject.AddComponent<ClueAbilityLock>().Init(clue, AbilityKind.Binding,
                        "The shelf holding this record is coming apart. Bind it still [F] to read it.",
                        "\"Hold until I have read it.\" The shelf goes still.", shake: true);
                    break;

                case AbilityKind.BorrowedPatterns:
                    clue.gameObject.AddComponent<ClueAbilityLock>().Init(clue, AbilityKind.BorrowedPatterns,
                        "The case opens only for someone who moves like its keeper. Borrow the keeper's gestures [F].",
                        "The right gesture, the right pause, the right tilt of the head. The case opens as if for its keeper.", shake: false);
                    break;

                default:
                    clue.gameObject.AddComponent<ClueAbilityLock>().Init(clue, AbilityKind.ProbabilitySight,
                        "Three drawers, and only one of them is likely to hold it. Use Probability Sight [F].",
                        "The left drawer: 74%. It is there.", shake: false);
                    break;
            }
        }
    }
}
