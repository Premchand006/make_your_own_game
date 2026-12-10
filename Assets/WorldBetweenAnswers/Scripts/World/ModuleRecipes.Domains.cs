using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Signature modules for the City, the Orchard, the Salt Archive and the Stair-Sea.</summary>
    public static partial class ModuleRecipes
    {
        // ------------------------------------------------------------------ City That Borrows Dawn: carry the light

        static void BuildDawnRelay(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            const float W = 16f, L = 18f, beamY = 1.3f;
            float s = r.Chance(0.5f) ? 1f : -1f; // the layout is mirrored per seed
            var center = e + V(0f, 0f, L * 0.5f);
            c.Floor("Relay Plaza", center, W, L, c.Palette.Ground(r));

            Vector3 At(float x, float z) => e + V(x * s, beamY, z);

            // The dawn source: light trapped in a copper housing, aimed down the plaza.
            var sourcePos = At(-5f, 2f);
            Geo.Box(c.Root, "Dawn Housing", sourcePos + V(0f, 0f, -0.75f), V(1.4f, 2.6f, 0.8f), c.Palette.Accent);
            Geo.Sphere(c.Root, "Trapped Dawn", sourcePos + V(0f, 0f, -0.2f), 0.5f, c.Palette.Glow);

            // Mirror A turns the light across the plaza, mirror B turns it toward the tower.
            // Both are set wrong; a decoy stands where it can never help.
            float correct = s > 0f ? 135f : 45f;
            BuildMirror(c, At(-5f, 9f), WrongAngle(r, correct));
            BuildMirror(c, At(5f, 9f), WrongAngle(r, correct));
            BuildMirror(c, At(0f, 14f), r.Pick(new[] { 0f, 45f, 90f, 135f }));

            var receiverPos = At(5f, 16f);
            var receiver = Geo.Box(c.Root, "Dawn Receiver", receiverPos, V(1.4f, 1.4f, 0.5f), c.Palette.Accent);
            Geo.Box(c.Root, "Next Tower", receiverPos + V(0f, 2.5f, 1.1f), V(2f, 8f, 1.6f), c.Palette.Structure(r));

            var gate = Geo.Box(c.Root, "Night Gate", e + V(0f, 2f, L - 0.3f), V(W, 4f, 0.4f), c.Palette.Dark(r));

            var source = new GameObject("Dawn Beam");
            source.transform.SetParent(c.Root, false);
            source.transform.position = sourcePos;
            source.AddComponent<DawnBeam>().Init(receiver.GetComponent<Collider>(), receiver.GetComponent<Renderer>(), gate.transform, c.Palette.Glow);

            foreach (float x in new[] { -6.5f, 6.5f })
            {
                var plinth = e + V(x, 0f, 12.5f);
                Geo.Box(c.Root, "Memory Plinth", plinth + V(0f, 0.5f, 0f), V(0.8f, 1f, 0.8f), c.Palette.Structure(r));
                c.AddClueSpot(ClueSpotKind.Surface, plinth + V(0f, 1f, 0f));
            }

            Decorate(c, center, W, L);
            c.SafePoint = e + V(0f, 0f, 3f);
            c.Exit = e + V(0f, 0f, L);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = "Dawn relay: turn two mirrors to carry the light to the next tower. The night gate opens when it arrives.";
        }

        static float WrongAngle(DeterministicRandom r, float correct)
        {
            var options = new List<float>();
            foreach (float a in new[] { 0f, 45f, 90f, 135f })
                if (!Mathf.Approximately(a, correct)) options.Add(a);
            return r.Pick(options);
        }

        static void BuildMirror(ModuleContext c, Vector3 position, float yaw)
        {
            var root = new GameObject("Relay Mirror");
            root.transform.SetParent(c.Root, false);
            root.transform.position = position;
            Geo.Cylinder(root.transform, "Mirror Post", position - V(0f, 0.85f, 0f), 0.1f, 0.9f, c.Palette.Dark(c.Rng), collider: false);
            var pane = Geo.Box(root.transform, "Mirror Pane", position, V(1.4f, 1f, 0.08f), c.Palette.Mirror);
            root.AddComponent<LightMirror>().Init(pane.transform, yaw);
        }

        // ------------------------------------------------------------------ Orchard of Almosts: paths that cannot all be taken

        static void BuildBranchFork(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            c.Floor("Fork Root", e + V(0f, 0f, 2f), 4f, 4f, c.Palette.Ground(r));

            float[] lateral = { 2.6f, 4.2f, 4.2f, 2.6f };
            float[] centersZ = { 5.5f, 8.5f, 11.5f, 14.5f };
            var heights = new float[4];
            for (int i = 0; i < 4; i++)
                heights[i] = Mathf.Clamp((i == 0 ? 0f : heights[i - 1]) + r.Range(-0.4f, 0.5f), -1f, 1f);

            var prunerGo = new GameObject("Branch Pruner");
            prunerGo.transform.SetParent(c.Root, false);
            var pruner = prunerGo.AddComponent<BranchPruner>();
            int group = c.World.NextClueGroup();

            foreach (float side in new[] { -1f, 1f })
            {
                string label = side < 0f ? "left" : "right";
                var platforms = new List<GameObject>();
                var edge = e + V(0f, 0f, 4f);
                for (int i = 0; i < 4; i++)
                {
                    var top = e + V(side * lateral[i], heights[i], centersZ[i]);
                    // An unscaled anchor carries the platform and anything placed on it, so evidence is not distorted by the box's scale.
                    var anchor = new GameObject($"Branch ({label}) {i + 1}");
                    anchor.transform.SetParent(c.Root, false);
                    anchor.transform.position = top;
                    c.Floor("Branch Platform", top, 2.4f, 2f, c.Palette.Structure(r)).transform.SetParent(anchor.transform, true);
                    platforms.Add(anchor);
                    c.AddHop(edge, top - V(0f, 0f, 1f), $"{label} branch {i + 1}");
                    edge = top + V(0f, 0f, 1f);
                    if (i == 1) c.AddClueSpot(ClueSpotKind.Surface, top + V(0.5f * side, 0f, 0f), parent: anchor.transform, group: group, unstable: true);
                }
                c.AddHop(edge, new Vector3(e.x + side * 2.6f, heights[3], e.z + 16f), $"{label} branch to landing");
                pruner.AddBranch(new Bounds(e + V(side * lateral[0], heights[0] + 1.5f, centersZ[0]), V(2.6f, 3f, 2.2f)), platforms, label);

                // Hand-shaped boughs rise beside each branch.
                for (int i = 0; i < 2; i++)
                    Geo.Sphere(c.Root, "Almost-Fruit", e + V(side * (lateral[i * 2] + 1.6f), heights[i * 2] + 1.4f, centersZ[i * 2]), 0.45f, c.Palette.AccentGlow);
            }

            var landing = e + V(0f, heights[3], 18f);
            c.Floor("Branch Landing", landing, 6.4f, 4f, c.Palette.Ground(r));

            Decorate(c, e + V(0f, 0f, 10f), 10f, 20f);
            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.Exit = e + V(0f, heights[3], 20f);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = "A fork in the orchard: walking one branch prunes the other.";
        }

        // ------------------------------------------------------------------ Salt Archive: the tide decides when you may cross

        static void BuildTideWalk(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            const float drop = 1f, segmentLength = 6f, causewayWidth = 2.6f;
            float low = e.y - drop;

            c.Floor("Shore", e + V(0f, 0f, 1.5f), 4f, 3f, c.Palette.Ground(r));
            var cursor = e + V(0f, -drop, 6f);
            Slope(c, "Shore Steps", e + V(0f, 0f, 3f), cursor, causewayWidth, c.Palette.Structure(r));

            int segments = r.Range(3, 5);
            for (int i = 0; i < segments; i++)
            {
                c.Floor($"Causeway {i + 1}", cursor + V(0f, 0f, segmentLength * 0.5f), causewayWidth, segmentLength, c.Palette.Structure(r));

                // A salt refuge above the high-tide line at the end of every stretch.
                float side = i % 2 == 0 ? 1f : -1f;
                var refuge = cursor + V(side * 2.3f, 1.1f, segmentLength - 1.5f);
                c.Floor("Salt Refuge", refuge, 2f, 2f, c.Palette.Ground(r));
                Geo.Box(c.Root, "Refuge Column", refuge - V(0f, 3.6f, 0f), V(1.4f, 6f, 1.4f), c.Palette.Structure(r), collider: false);
                c.AddHop(cursor + V(side * causewayWidth * 0.5f, 0f, segmentLength - 1.5f), refuge - V(side * 1f, 0f, 0f), $"salt refuge {i + 1}");
                c.AddClueSpot(ClueSpotKind.Surface, refuge + V(side * 0.5f, 0f, 0.5f));
                cursor += V(0f, 0f, segmentLength);
            }

            var top = cursor + V(0f, drop, 3f);
            Slope(c, "Landing Steps", cursor, top, causewayWidth, c.Palette.Structure(r));
            c.Floor("Landing", top + V(0f, 0f, 1.5f), 4f, 3f, c.Palette.Ground(r));
            c.Exit = top + V(0f, 0f, 3f);

            float length = c.Exit.z - e.z;
            var sea = Geo.Box(c.Root, "Sea", V(e.x, low - 1.5f, e.z + length * 0.5f), V(40f, 1f, length + 20f), c.Palette.Water, collider: false);
            var tide = sea.AddComponent<TideWater>();
            float period = r.Range(13f, 17f);
            tide.Init(low - 1.2f, low + 0.9f, period, r.Range(0f, period),
                new Bounds(V(e.x, low, e.z + 3f + (length - 6f) * 0.5f), V(causewayWidth + 1f, 10f, length - 6f)));

            Decorate(c, e + V(0f, 0f, length * 0.5f), 8f, length);
            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = $"A tidal causeway, {segments} stretches long. The tide turns every {period:0} s; wait it out on the salt refuges.";
        }

        // ------------------------------------------------------------------ Stair-Sea: islands that drift between cliffs

        static void BuildDriftIslands(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            c.Floor("Near Cliff", e + V(0f, 0f, 2f), 6f, 4f, c.Palette.Ground(r));
            var edge = e + V(0f, 0f, 4f);

            int count = r.Range(3, 5);
            for (int i = 0; i < count; i++)
            {
                float gap = c.Conservative ? 1.4f : r.Range(1.4f, 2.2f);
                float rise = c.Conservative ? 0f : r.Range(-0.4f, 0.6f);
                var origin = new Vector3(e.x, edge.y + rise, edge.z + gap + 1.6f);
                var island = BuildIsland(c, origin, i, r);
                c.AddHop(edge, origin - V(0f, 0f, 1.6f), $"drifting island {i + 1} (timed: wait for it to come level)");
                c.AddClueSpot(ClueSpotKind.Surface, origin + V(0.8f, 0f, 0.8f), parent: island, unstable: true);
                edge = origin + V(0f, 0f, 1.6f);
            }

            var farTop = edge + V(0f, 0f, 1.6f + 2f);
            c.Floor("Far Cliff", farTop, 6f, 4f, c.Palette.Ground(r));
            c.AddHop(edge, edge + V(0f, 0f, 1.6f), "far cliff (timed)");
            c.Exit = farTop + V(0f, 0f, 2f);

            // An object weighs as much as it is remembered. Here, very little is remembered.
            float length = c.Exit.z - e.z;
            var zone = new GameObject("Light Gravity");
            zone.transform.SetParent(c.Root, false);
            zone.AddComponent<GravityZone>().Configure(new Bounds(V(e.x, e.y, e.z + length * 0.5f), V(16f, 30f, length)), 0.7f);

            Decorate(c, e + V(0f, 0f, length * 0.5f), 8f, length);
            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson);
            c.Module.Summary = $"{count} islands drifting between cliffs, under light gravity.";
        }

        static Transform BuildIsland(ModuleContext c, Vector3 origin, int index, DeterministicRandom r)
        {
            var root = new GameObject($"Drifting Island {index + 1}");
            root.transform.SetParent(c.Root, false);
            root.transform.position = origin;
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            Geo.Box(root.transform, "Island Top", origin - V(0f, 0.3f, 0f), V(3.2f, 0.6f, 3.2f), c.Palette.Ground(r));
            Geo.Sphere(root.transform, "Island Root", origin - V(0f, 1.6f, 0f), 2.8f, c.Palette.Dark(r));
            c.World.NoteFloor(origin.y);

            var platform = root.AddComponent<MovingPlatform>();
            platform.Configure(origin, Vector3.right, r.Range(2f, 3.2f), r.Range(5f, 8f), r.Range(0f, Mathf.PI * 2f));
            return root.transform;
        }
    }
}
