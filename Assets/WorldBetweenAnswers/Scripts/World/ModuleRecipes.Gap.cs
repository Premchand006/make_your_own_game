using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// The broken path. An 8 m gap that no one can jump. Each protagonist crosses it in their own
    /// way, and each crossing sits in its own lane:
    /// Binding (a bridge held by a vow), Absence Reading (stones the Measure removed),
    /// Echo Reconstruction (an echo of the old bridge, partly misremembered),
    /// Borrowed Patterns (pillars only a borrowed leap can reach), and
    /// Probability Sight (tiles that may or may not hold).
    /// The protagonist's own crossing is always present; others appear by chance.
    /// </summary>
    public static partial class ModuleRecipes
    {
        const float GapLength = 8f;
        const float LaneWidth = 4.5f;

        static void BuildGap(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            const float nearLength = 6f, farLength = 6f;

            var own = c.Plan.Protagonist.Ability;
            var solutions = new List<AbilityKind> { own };
            foreach (AbilityKind kind in Enum.GetValues(typeof(AbilityKind)))
                if (kind != own && r.Chance(0.3f)) solutions.Add(kind);
            r.Shuffle(solutions);

            float width = solutions.Count * LaneWidth + 1.5f;
            c.Floor("Near Ledge", e + V(0f, 0f, nearLength * 0.5f), width, nearLength, c.Palette.Ground(r));
            var farStart = e + V(0f, 0f, nearLength + GapLength);
            c.Floor("Far Ledge", farStart + V(0f, 0f, farLength * 0.5f), width, farLength, c.Palette.Ground(r));
            Geo.Box(c.Root, "Ravine Floor", e + V(0f, -14f, nearLength + GapLength * 0.5f), V(width + 10f, 1f, GapLength + 4f), c.Palette.Dark(r), collider: false);

            var nearEdge = e + V(0f, 0f, nearLength);
            var names = new List<string>();
            for (int i = 0; i < solutions.Count; i++)
            {
                var lane = nearEdge + V((i - (solutions.Count - 1) * 0.5f) * LaneWidth, 0f, 0f);
                names.Add(BuildCrossing(c, solutions[i], lane));
            }
            c.AddHop(nearEdge, farStart, "the broken path", solutions.ToArray());

            Decorate(c, e + V(0f, 0f, (nearLength + GapLength + farLength) * 0.5f), width, nearLength + GapLength + farLength);
            c.SafePoint = e + V(0f, 0f, 2.5f);
            c.Exit = farStart + V(0f, 0f, farLength);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson);
            c.Module.Summary = "Broken path: " + string.Join("; ", names) + ".";
        }

        static string BuildCrossing(ModuleContext c, AbilityKind kind, Vector3 lane)
        {
            switch (kind)
            {
                case AbilityKind.Binding: BuildBindableBridge(c, lane); return "a bridge that holds only under a vow";
                case AbilityKind.AbsenceReading: BuildAbsentStones(c, lane); return "stepping stones the Measure removed";
                case AbilityKind.EchoReconstruction: BuildEchoBridge(c, lane); return "the echo of a bridge, partly misremembered";
                case AbilityKind.BorrowedPatterns: BuildPatternPillars(c, lane); return "pillars only a borrowed leap can reach";
                default: BuildProbabilityTiles(c, lane); return "tiles that may or may not hold";
            }
        }

        static void BuildBindableBridge(ModuleContext c, Vector3 nearEdge)
        {
            var r = c.Rng;
            var root = new GameObject("Bindable Bridge");
            root.transform.SetParent(c.Root, false);
            var bridge = root.AddComponent<BindableBridge>();

            int planks = Mathf.RoundToInt(GapLength);
            float plankDepth = GapLength / planks;
            var plankMaterial = c.Palette.Accent;
            for (int i = 0; i < planks; i++)
            {
                var boundPos = nearEdge + V(0f, -0.15f, plankDepth * (i + 0.5f));
                var fallenPos = boundPos + V(r.Range(-0.8f, 0.8f), r.Range(-6f, -3.5f), r.Range(-0.3f, 0.3f));
                var fallenRot = Quaternion.Euler(r.Range(-50f, 50f), r.Range(-30f, 30f), r.Range(-60f, 60f));
                var plank = Geo.Box(root.transform, $"Plank {i + 1}", fallenPos, V(2.4f, 0.3f, plankDepth * 0.92f), plankMaterial);
                plank.transform.rotation = fallenRot;
                bridge.AddPlank(plank.transform, new Pose(boundPos, Quaternion.identity), new Pose(fallenPos, fallenRot));
            }

            foreach (float z in new[] { 0f, GapLength })
            foreach (float side in new[] { -1.4f, 1.4f })
                Geo.Cylinder(root.transform, "Vow Post", nearEdge + V(side, 1.1f, z), 0.12f, 2.2f, plankMaterial);

            var condition = r.Chance(0.5f) ? BindableBridge.VowCondition.NoTurningBack : BindableBridge.VowCondition.BeforeTheCountOfTwelve;
            bridge.Configure(condition, nearEdge.z, nearEdge.z + GapLength, nearEdge + Vector3.up);
        }

        static void BuildAbsentStones(ModuleContext c, Vector3 nearEdge)
        {
            var r = c.Rng;
            const int count = 3;
            float spacing = GapLength / (count + 1);
            float wallX = nearEdge.x + 2f;
            Geo.Box(c.Root, "Ravine Wall", V(wallX, nearEdge.y - 3f, nearEdge.z + GapLength * 0.5f), V(0.3f, 6f, GapLength), c.Palette.Structure(r), collider: false);

            for (int i = 0; i < count; i++)
            {
                float z = nearEdge.z + spacing * (i + 1);
                var top = V(nearEdge.x + r.Range(-0.4f, 0.4f), nearEdge.y, z);
                var stone = Geo.Box(c.Root, $"Absent Stone {i + 1}", top - V(0f, 0.3f, 0f), V(1.5f, 0.6f, 1.5f), c.Palette.Quiet);
                stone.AddComponent<AbsenceTrace>().Configure(permanent: false, hideColliders: true, linkedClue: null);

                // The stones are gone, but their shadows remain on the ravine wall.
                Geo.Box(c.Root, "Shadow of a Stone", V(wallX - 0.17f, nearEdge.y - 1.2f, z), V(0.04f, 1f, 1.5f), c.Palette.Void, collider: false);
            }
        }

        static void BuildEchoBridge(ModuleContext c, Vector3 nearEdge)
        {
            var r = c.Rng;
            int planks = Mathf.RoundToInt(GapLength);
            float plankDepth = GapLength / planks;

            // One or two planks are misremembered: they appear in the echo but hold nothing.
            // Never the first or last, never two side by side, so the route stays jumpable.
            var misremembered = new HashSet<int>();
            int wanted = r.Range(1, 3);
            for (int attempt = 0; attempt < 30 && misremembered.Count < wanted; attempt++)
            {
                int i = r.Range(1, planks - 1);
                if (misremembered.Contains(i) || misremembered.Contains(i - 1) || misremembered.Contains(i + 1)) continue;
                misremembered.Add(i);
            }

            // Physical evidence: the broken rails and the pegs that survived, under the real planks only.
            foreach (float side in new[] { -1.25f, 1.25f })
                Geo.Box(c.Root, "Broken Rail", nearEdge + V(side, -0.85f, GapLength * 0.5f), V(0.12f, 0.12f, GapLength), c.Palette.Dark(r), collider: false);

            for (int i = 0; i < planks; i++)
            {
                bool isFalse = misremembered.Contains(i);
                var center = nearEdge + V(0f, -0.15f, plankDepth * (i + 0.5f));
                var plank = Geo.Box(c.Root, isFalse ? "Echo Plank (misremembered)" : "Echo Plank", center, V(2.4f, 0.3f, plankDepth * 0.92f), isFalse ? c.Palette.EchoFalse : c.Palette.Echo);
                var trace = plank.AddComponent<AbsenceTrace>();
                trace.TraceKind = AbilityKind.EchoReconstruction;
                trace.Duration = 14f;
                trace.Configure(permanent: false, hideColliders: true, linkedClue: null, solid: !isFalse);

                if (isFalse) continue;
                foreach (float side in new[] { -1.25f, 1.25f })
                    Geo.Box(c.Root, "Surviving Peg", center + V(side, -0.5f, 0f), V(0.18f, 0.6f, 0.18f), c.Palette.Accent, collider: false);
            }
        }

        static void BuildPatternPillars(ModuleContext c, Vector3 nearEdge)
        {
            const float rise = 1.6f, size = 1.3f;
            float[] centers = { 2.9f, 5.6f };
            foreach (float z in centers)
            {
                var top = nearEdge + V(0f, rise, z);
                c.Floor("Leap Pillar", top, size, size, c.Palette.Structure(c.Rng));
                Geo.Box(c.Root, "Pillar Shaft", top - V(0f, 7f, 0f), V(size * 0.8f, 13f, size * 0.8f), c.Palette.Dark(c.Rng), collider: false);
            }

            // A creature that crosses here every day. Watch it, and borrow the way it moves.
            var go = new GameObject("Skimmer");
            go.transform.SetParent(c.Root, false);
            var creature = go.AddComponent<PatternCreature>();
            creature.Init(new[]
            {
                nearEdge + V(0f, 0f, -1.2f),
                nearEdge + V(0f, rise, centers[0]),
                nearEdge + V(0f, rise, centers[1]),
                nearEdge + V(0f, 0f, GapLength + 1.2f)
            }, "Skimmer's Leap", 1.75f, 1, 18f, c.Palette.Accent, c.Palette.Dark(c.Rng));
        }

        static void BuildProbabilityTiles(ModuleContext c, Vector3 nearEdge)
        {
            var r = c.Rng;
            const int rows = 4;
            float[] columns = { -1f, 1f };
            var holds = new bool[rows, 2];

            // One holding tile per row, forming a path that only shifts by one column at a time.
            int column = r.Range(0, 2);
            for (int row = 0; row < rows; row++)
            {
                if (row > 0 && r.Chance(0.45f)) column = 1 - column;
                holds[row, column] = true;
            }

            // "A choice that looks dangerous might allow someone to do something Iven could never have predicted."
            int surpriseRow = r.Range(0, rows);
            int surpriseColumn = holds[surpriseRow, 0] ? 1 : 0;
            holds[surpriseRow, surpriseColumn] = true;

            for (int row = 0; row < rows; row++)
            for (int col = 0; col < 2; col++)
            {
                bool onPath = holds[row, col] && !(row == surpriseRow && col == surpriseColumn);
                bool surprise = row == surpriseRow && col == surpriseColumn;
                float probability = onPath ? r.Range(0.72f, 0.95f) : surprise ? r.Range(0.18f, 0.35f) : r.Range(0.05f, 0.4f);
                var tile = Geo.Box(c.Root, "Probability Tile", nearEdge + V(columns[col], -0.15f, 1f + row * 2f), V(1.6f, 0.3f, 1.6f), c.Palette.Structure(r));
                tile.AddComponent<ProbabilityTile>().Init(holds[row, col], probability);
            }
        }
    }
}
