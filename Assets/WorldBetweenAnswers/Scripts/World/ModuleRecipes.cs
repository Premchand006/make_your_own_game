using System;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Everything a recipe needs to assemble one module, and where it writes its results.</summary>
    public sealed class ModuleContext
    {
        public LevelModule Module;
        public GeneratedWorld World;
        public MissionPlan Plan;
        /// <summary>The domain this module belongs to. On the Convergence route it is the domain being echoed.</summary>
        public DomainDefinition Domain;
        public MaterialPalette Palette;
        public DeterministicRandom Rng;
        public Vector3 Entry;
        /// <summary>Set on the generator's last attempt: recipes keep their variation inside a tighter, always-valid range.</summary>
        public bool Conservative;

        public Vector3 Exit;
        public Vector3 SafePoint;

        public Transform Root => Module.transform;

        public GameObject Floor(string name, Vector3 top, float width, float depth, Material material, float thickness = 0.6f)
        {
            World.NoteFloor(top.y);
            return Geo.Box(Root, name, top - Vector3.up * (thickness * 0.5f), new Vector3(width, thickness, depth), material);
        }

        public void AddHop(Vector3 from, Vector3 to, string label, params AbilityKind[] solutions) =>
            World.Hops.Add(new Hop { From = from, To = to, Label = label, Solutions = solutions, ModuleIndex = Module.Index });

        public void AddClueSpot(ClueSpotKind kind, Vector3 position, Bell bell = null, Transform parent = null, int group = -1, bool unstable = false) =>
            World.ClueSpots.Add(new ClueSpot
            {
                Kind = kind,
                Position = position,
                Parent = parent != null ? parent : Root,
                Bell = bell,
                ModuleIndex = Module.Index,
                Group = group,
                Unstable = unstable
            });

        public CameraZone AddZone(CameraMode mode, Bounds area, float laneX = 0f)
        {
            var go = new GameObject($"Camera Zone ({mode.Label()})");
            go.transform.SetParent(Root, false);
            var zone = go.AddComponent<CameraZone>();
            zone.Mode = mode;
            zone.Area = area;
            zone.LaneX = laneX;
            zone.Module = Module;
            World.Zones.Add(zone);
            return zone;
        }

        public void SetModes(CameraMode preferred, params CameraMode[] supported)
        {
            Module.PreferredMode = preferred;
            Module.SupportedModes = supported;
        }
    }

    /// <summary>
    /// Authored module recipes. Each builds a compatible piece of route that starts at ctx.Entry and
    /// ends at ctx.Exit. Variation is limited to authored ranges, and the generator never invents
    /// arbitrary structures. The geometry is greybox, built to be replaced by modular art assets.
    /// Domain-specific modules live in the other ModuleRecipes.*.cs files.
    /// </summary>
    public static partial class ModuleRecipes
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Build(ModuleContext c)
        {
            switch (c.Module.Kind)
            {
                case ModuleKind.Start: BuildStart(c); break;
                case ModuleKind.Steps: BuildSteps(c); break;
                case ModuleKind.Ramp: BuildRamp(c); break;
                case ModuleKind.Gap: BuildGap(c); break;
                case ModuleKind.BellGrove: BuildBellGrove(c); break;
                case ModuleKind.InvestigationRoom: BuildInvestigationRoom(c); break;
                case ModuleKind.Trial25D: BuildTrial(c); break;
                case ModuleKind.QuietField: BuildQuietField(c); break;
                case ModuleKind.Altar: BuildAltar(c); break;
                case ModuleKind.DawnRelay: BuildDawnRelay(c); break;
                case ModuleKind.BranchFork: BuildBranchFork(c); break;
                case ModuleKind.TideWalk: BuildTideWalk(c); break;
                case ModuleKind.DriftIslands: BuildDriftIslands(c); break;
                case ModuleKind.FinalArena: BuildFinalArena(c); break;
                default: throw new ArgumentOutOfRangeException(nameof(c), c.Module.Kind, "No recipe for this module kind.");
            }
        }

        // ------------------------------------------------------------------ Start: the impossible arrival

        static void BuildStart(ModuleContext c)
        {
            var e = c.Entry;
            const float size = 10f;
            var top = e + V(0f, 0f, size * 0.5f);
            c.Floor("Arrival Floor", top, size, size, c.Palette.Ground(c.Rng));

            // Every expedition begins the same way: a door appears somewhere it should not exist.
            var doorPos = e + V(0f, 0f, 6.5f);
            var door = new GameObject("Impossible Door");
            door.transform.SetParent(c.Root, false);
            door.transform.position = doorPos;
            var frame = c.Palette.Structure(c.Rng);
            Geo.Box(door.transform, "Post L", doorPos + V(-1.15f, 1.6f, 0f), V(0.3f, 3.2f, 0.4f), frame);
            Geo.Box(door.transform, "Post R", doorPos + V(1.15f, 1.6f, 0f), V(0.3f, 3.2f, 0.4f), frame);
            Geo.Box(door.transform, "Lintel", doorPos + V(0f, 3.35f, 0f), V(2.6f, 0.3f, 0.4f), frame);
            Geo.Box(door.transform, "Threshold Light", doorPos + V(0f, 1.6f, 0f), V(2.0f, 3.2f, 0.04f), c.Palette.Glow, collider: false);
            var trigger = door.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = V(0f, 1.6f, 0f);
            trigger.size = V(2.6f, 3.4f, 1.4f);
            door.AddComponent<ImpossibleDoor>();

            Decorate(c, top, size, size);
            c.SafePoint = e + V(0f, 0f, 2f);
            c.Exit = e + V(0f, 0f, size);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = "Arrival: the impossible door.";
        }

        // ------------------------------------------------------------------ Steps: platforming over a drop

        static void BuildSteps(ModuleContext c)
        {
            var r = c.Rng;
            int count = r.Range(3, 6);
            Vector3 edge = c.Entry;
            float x = c.Entry.x;

            for (int i = 0; i < count; i++)
            {
                float gap = c.Conservative ? r.Range(1.2f, 2.0f) : r.Range(1.3f, 2.9f);
                float rise = c.Conservative ? r.Range(-0.6f, 0.6f) : r.Range(-0.9f, 1.1f);
                float lateral = c.Conservative ? 0f : r.Range(-1f, 1f);
                float depth = r.Range(2.4f, 3.4f);
                float width = r.Range(2.4f, 3.4f);
                x = Mathf.Clamp(x + lateral, c.Entry.x - 3.5f, c.Entry.x + 3.5f);

                var near = new Vector3(x, edge.y + rise, edge.z + gap);
                var top = near + V(0f, 0f, depth * 0.5f);
                c.Floor($"Step {i + 1}", top, width, depth, c.Palette.Structure(r));
                Geo.Box(c.Root, "Support", top - V(0f, 6.6f, 0f), V(width * 0.35f, 12f, depth * 0.35f), c.Palette.Dark(r), collider: false);
                c.AddHop(edge, near, $"step {i + 1}");

                if (i == 0) c.SafePoint = top;
                edge = near + V(0f, 0f, depth);
            }

            c.Exit = edge;
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = $"{count} platforms over a drop.";
        }

        // ------------------------------------------------------------------ Ramp: a sloped walkway

        static void BuildRamp(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            float length = r.Range(7f, 10f);
            float rise = c.Conservative ? r.Range(-1f, 1f) : r.Range(-1.5f, 2.2f);
            var exit = e + V(0f, rise, length);
            Slope(c, "Ramp", e, exit, 3.4f, c.Palette.Structure(r));

            Decorate(c, (e + exit) * 0.5f, 3.4f, length);
            c.SafePoint = Vector3.Lerp(e, exit, 0.15f);
            c.Exit = exit;
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = $"Ramp, {rise:+0.0;-0.0} m over {length:0.0} m.";
        }

        /// <summary>A walkable slab whose top surface runs exactly from start to end.</summary>
        static GameObject Slope(ModuleContext c, string name, Vector3 start, Vector3 end, float width, Material material)
        {
            const float thickness = 0.6f;
            var delta = end - start;
            float run = new Vector2(delta.x, delta.z).magnitude;
            var rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            var slab = Geo.Box(c.Root, name, (start + end) * 0.5f + rotation * (Vector3.down * thickness * 0.5f), V(width, thickness, delta.magnitude), material);
            slab.transform.rotation = rotation;
            c.World.NoteFloor(Mathf.Min(start.y, end.y));
            if (run < 0.01f) Debug.LogWarning("[ModuleRecipes] Degenerate slope.");
            return slab;
        }

        // ------------------------------------------------------------------ Bell grove: promises made audible

        static void BuildBellGrove(ModuleContext c)
        {
            var r = c.Rng;
            const float size = 14f, radius = 4.6f;
            var center = c.Entry + V(0f, 0f, size * 0.5f);
            c.Floor("Grove Floor", center, size, size, c.Palette.Ground(r));

            float[] pentatonic = { 0f, 2f, 4f, 7f, 9f, 12f, 14f };
            float baseHz = r.Pick(new[] { 196f, 220f, 246.94f });
            int bells = r.Range(5, 8);
            int rightCount = (bells + 1) / 2;
            for (int i = 0; i < bells; i++)
            {
                // Bells stand on two arcs either side of the path, leaving the centre clear.
                bool right = i < rightCount;
                int k = right ? i : i - rightCount;
                int arcCount = right ? rightCount : bells - rightCount;
                float t = arcCount == 1 ? 0.5f : k / (float)(arcCount - 1);
                float angle = Mathf.Lerp(35f, 145f, t) + (right ? 0f : 180f) + r.Range(-6f, 6f);
                var basePos = center + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * radius;
                float hz = baseHz * Mathf.Pow(2f, pentatonic[i % pentatonic.Length] / 12f);
                BuildBell(c, basePos, center, hz);
            }

            Decorate(c, center, size, size);
            c.SafePoint = c.Entry + V(0f, 0f, 2f);
            c.Exit = c.Entry + V(0f, 0f, size);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = $"A grove of {bells} bells.";
        }

        static void BuildBell(ModuleContext c, Vector3 basePos, Vector3 center, float frequency)
        {
            var look = center - basePos;
            look.y = 0f;
            var root = new GameObject("Bell");
            root.transform.SetParent(c.Root, false);
            root.transform.SetPositionAndRotation(basePos, Quaternion.LookRotation(look.normalized, Vector3.up));
            var forward = root.transform.forward;

            var metal = c.Palette.Accent;
            Geo.Cylinder(root.transform, "Bell Post", basePos + Vector3.up * 1.6f, 0.12f, 3.2f, c.Palette.Structure(c.Rng));
            Geo.Box(root.transform, "Crossbar", basePos + Vector3.up * 3.05f + forward * 0.45f, V(0.15f, 0.15f, 1f), c.Palette.Structure(c.Rng), collider: false);

            var pivot = new GameObject("Swing").transform;
            pivot.SetParent(root.transform, false);
            pivot.position = basePos + Vector3.up * 2.95f + forward * 0.8f;
            Geo.Cylinder(pivot, "Bell Body", pivot.position - Vector3.up * 0.4f, 0.32f, 0.6f, metal, collider: false);
            Geo.Cylinder(pivot, "Bell Lip", pivot.position - Vector3.up * 0.7f, 0.38f, 0.08f, metal, collider: false);

            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = V(0f, 2.3f, 0.8f);
            trigger.size = V(1.4f, 2f, 1.4f);

            var bell = root.AddComponent<Bell>();
            bell.Init(pivot, frequency);
            c.AddClueSpot(ClueSpotKind.Bell, pivot.position, bell);
        }

        // ------------------------------------------------------------------ Investigation room (first person)

        static void BuildInvestigationRoom(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            const float W = 10f, L = 12f, H = 4f, T = 0.3f, Door = 2.4f;
            var center = e + V(0f, 0f, L * 0.5f);
            c.Floor("Room Floor", center, W, L, c.Palette.Ground(r));

            var wall = c.Palette.Structure(r);
            Geo.Box(c.Root, "Wall West", center + V(-W * 0.5f, H * 0.5f, 0f), V(T, H, L), wall);
            Geo.Box(c.Root, "Wall East", center + V(W * 0.5f, H * 0.5f, 0f), V(T, H, L), wall);
            foreach (float z in new[] { e.z, e.z + L })
            {
                float segment = (W - Door) * 0.5f;
                Geo.Box(c.Root, "Wall", V(e.x - Door * 0.5f - segment * 0.5f, e.y + H * 0.5f, z), V(segment, H, T), wall);
                Geo.Box(c.Root, "Wall", V(e.x + Door * 0.5f + segment * 0.5f, e.y + H * 0.5f, z), V(segment, H, T), wall);
                Geo.Box(c.Root, "Lintel", V(e.x, e.y + (H + 2.6f) * 0.5f, z), V(Door, H - 2.6f, T), wall);
            }
            Geo.Box(c.Root, "Ceiling", center + V(0f, H + T * 0.5f, 0f), V(W + T, T, L + T), c.Palette.Dark(r));

            // Doors that open onto decisions someone avoided. The Quiet has sealed some of them.
            foreach (float side in new[] { -1f, 1f })
            foreach (float z in new[] { 2.2f, 9.8f })
            {
                bool sealedByQuiet = r.Chance(0.5f);
                Geo.Box(c.Root, sealedByQuiet ? "Sealed Door" : "Second Door",
                    V(e.x + side * (W * 0.5f - T * 0.5f - 0.03f), e.y + 1.2f, e.z + z), V(0.06f, 2.4f, 1.2f),
                    sealedByQuiet ? c.Palette.Quiet : c.Palette.Void, collider: false);
            }

            var tableMaterial = c.Palette.Dark(r);
            foreach (var offset in new[] { V(-2.8f, 0f, 3.5f), V(2.8f, 0f, 3.5f), V(-2.8f, 0f, 8.5f), V(2.8f, 0f, 8.5f) })
            {
                var p = e + offset;
                Geo.Box(c.Root, "Table", p + V(0f, 0.45f, 0f), V(1.6f, 0.9f, 1f), tableMaterial);
                c.AddClueSpot(ClueSpotKind.Surface, p + V(0f, 0.9f, 0f));
            }

            Geo.PointLight(c.Root, center + V(0f, H - 0.6f, 0f), c.Domain.Accent, 11f, 1.6f);
            c.AddZone(CameraMode.FirstPerson, new Bounds(center + V(0f, H * 0.5f, 0f), V(W - 0.6f, H, L - 1.2f)));

            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.Exit = e + V(0f, 0f, L);
            c.SetModes(CameraMode.FirstPerson, CameraMode.FirstPerson, CameraMode.ThirdPerson);
            c.Module.Summary = RoomName(c.Domain.Id) + " (first-person investigation).";
        }

        static string RoomName(DomainId domain)
        {
            switch (domain)
            {
                case DomainId.BellForest: return "The bell-warden's hut";
                case DomainId.CityThatBorrowsDawn: return "The blamed engineer's workshop";
                case DomainId.OrchardOfAlmosts: return "The grafting house";
                case DomainId.SaltArchive: return "A salt cave full of echoes";
                case DomainId.StairSea: return "A ship's cabin hanging from a cliff";
                case DomainId.Convergence: return "The founders' council chamber";
                default: return "A room of second doors";
            }
        }

        // ------------------------------------------------------------------ 2.5D trial: a silhouette crossing

        static void BuildTrial(ModuleContext c)
        {
            var r = c.Rng;
            var e = c.Entry;
            float laneX = e.x;
            c.Floor("Trial Entry", e + V(0f, 0f, 1.5f), 3f, 3f, c.Palette.Ground(r));

            Vector3 edge = e + V(0f, 0f, 3f);
            float minY = e.y, maxY = e.y;
            int count = r.Range(5, 8);
            var silhouette = c.Palette.Dark(r);
            for (int i = 0; i < count; i++)
            {
                float gap = c.Conservative ? r.Range(1.2f, 1.8f) : r.Range(1.2f, 2.6f);
                float rise = c.Conservative ? r.Range(-0.5f, 0.5f) : r.Range(-1f, 1.1f);
                float depth = r.Range(1.6f, 2.6f);
                var near = new Vector3(laneX, edge.y + rise, edge.z + gap);
                c.Floor($"Trial Platform {i + 1}", near + V(0f, 0f, depth * 0.5f), 2f, depth, silhouette);
                c.AddHop(edge, near, $"trial platform {i + 1}");
                edge = near + V(0f, 0f, depth);
                minY = Mathf.Min(minY, edge.y);
                maxY = Mathf.Max(maxY, edge.y);
            }

            c.Floor("Trial Exit", edge + V(0f, 0f, 1.5f), 3f, 3f, c.Palette.Ground(r));
            c.Exit = edge + V(0f, 0f, 3f);

            // A lit wall behind the lane so the platforms read as silhouettes from the side camera.
            float length = c.Exit.z - e.z;
            float midY = (minY + maxY) * 0.5f;
            Geo.Box(c.Root, "Silhouette Backdrop", V(laneX - 3.5f, midY + 1f, e.z + length * 0.5f), V(0.3f, maxY - minY + 14f, length + 8f), c.Palette.Backdrop, collider: false);
            c.AddZone(CameraMode.TwoPointFiveD, new Bounds(V(laneX, midY + 1f, e.z + length * 0.5f), V(6f, maxY - minY + 16f, length - 1f)), laneX);

            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.SetModes(CameraMode.TwoPointFiveD, CameraMode.TwoPointFiveD, CameraMode.ThirdPerson);
            c.Module.Summary = $"2.5D silhouette trial, {count} platforms.";
        }

        // ------------------------------------------------------------------ Quiet field: order that removes life

        static void BuildQuietField(ModuleContext c)
        {
            const float size = 14f;
            var e = c.Entry;
            var center = e + V(0f, 0f, size * 0.5f);
            var quiet = c.Palette.Quiet;
            c.Floor("Quiet Floor", center, size, size, quiet);

            // Grass grows in perfect rows.
            for (float x = -6f; x <= 6.01f; x += 0.8f)
            {
                if (Mathf.Abs(x) < 1.4f) continue;
                for (float z = 1f; z <= 13.01f; z += 0.8f)
                    Geo.Box(c.Root, "Row Grass", e + V(x, 0.2f, z), V(0.12f, 0.4f, 0.12f), quiet, collider: false);
            }

            // Every repaired statue has the same face.
            foreach (float sx in new[] { -4.5f, 4.5f })
            foreach (float sz in new[] { 3.5f, 10.5f })
            {
                var p = e + V(sx, 0f, sz);
                Geo.Box(c.Root, "Pedestal", p + V(0f, 0.4f, 0f), V(1f, 0.8f, 1f), quiet);
                Geo.Cylinder(c.Root, "Statue", p + V(0f, 1.5f, 0f), 0.35f, 1.4f, quiet, collider: false);
                Geo.Sphere(c.Root, "Identical Face", p + V(0f, 2.5f, 0f), 0.5f, quiet);
            }

            var fieldGo = new GameObject("Quiet Field");
            fieldGo.transform.SetParent(c.Root, false);
            fieldGo.AddComponent<QuietField>().Area = new Bounds(center + Vector3.up * 2f, V(size, 6f, size));

            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.Exit = e + V(0f, 0f, size);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = "Where the Quiet has advanced.";
        }

        // ------------------------------------------------------------------ Altar: the Counterproof and the choice

        static void BuildAltar(ModuleContext c)
        {
            var r = c.Rng;
            bool origin = c.Domain.Id == DomainId.Convergence;
            float size = origin ? 16f : 10f;
            var e = c.Entry;
            var center = e + V(0f, 0f, size * 0.5f);
            c.Floor(origin ? "Origin Floor" : "Altar Floor", center, size, size, c.Palette.Ground(r));

            var pedestalPos = e + V(0f, 0f, size * 0.6f);
            var pedestal = Geo.Box(c.Root, "Counterproof Pedestal", pedestalPos + V(0f, 0.55f, 0f), V(1f, 1.1f, 0.8f), c.Palette.Structure(r));
            var proof = Geo.Box(c.Root, "Counterproof", pedestalPos + V(0f, 1.2f, 0f), V(0.55f, 0.04f, 0.7f), c.Palette.Accent, collider: false);
            proof.transform.rotation = Quaternion.Euler(-25f, 0f, 0f);
            var altar = pedestal.AddComponent<CounterproofAltar>();
            altar.Visual = proof.transform;
            c.World.Altar = altar;

            if (origin)
            {
                // The Origin Engine: where the founders voted. Twenty identical seats, nine of them erased.
                for (int i = 0; i < 20; i++)
                {
                    float angle = i * 18f;
                    var seat = pedestalPos + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 5.5f;
                    bool erased = i % 20 >= 11;
                    Geo.Box(c.Root, erased ? "Erased Seat" : "Founder's Seat", seat + V(0f, 0.5f, 0f), V(0.7f, 1f, 0.7f), erased ? c.Palette.Void : c.Palette.Quiet, collider: !erased);
                }
                for (int i = 0; i < 24; i++)
                {
                    float angle = i * 15f;
                    Geo.Box(c.Root, "Halo", pedestalPos + V(0f, 7f, 0f) + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 4f, V(0.4f, 0.4f, 1.2f), c.Palette.Quiet, collider: false)
                        .transform.rotation = Quaternion.Euler(0f, angle, 0f);
                }
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    float angle = 30f + 60f * i;
                    Geo.Box(c.Root, "Standing Stone", pedestalPos + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 3.2f + V(0f, 0.25f, 0f), V(0.6f, 0.5f, 0.6f), c.Palette.Dark(r));
                }
            }
            Geo.PointLight(c.Root, pedestalPos + V(0f, 3f, 0f), c.Domain.Accent, 9f, 1.4f);

            Decorate(c, center, size, size);
            c.SafePoint = e + V(0f, 0f, 1.5f);
            c.Exit = e + V(0f, 0f, size);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson, CameraMode.FirstPerson);
            c.Module.Summary = origin ? "The Origin Engine, where the Measure was made." : "The Counterproof and the choice.";
        }

        // ------------------------------------------------------------------ Domain visual grammar

        /// <summary>Set dressing in each domain's silhouette language, placed outside the walkable area. No colliders.</summary>
        static void Decorate(ModuleContext c, Vector3 top, float width, float depth)
        {
            var r = c.Rng;
            float Side() => r.Chance(0.5f) ? -1f : 1f;

            switch (c.Domain.Id)
            {
                case DomainId.BellForest:
                    // Heavy tree forms rising out of the fog.
                    for (int i = r.Range(2, 5); i > 0; i--)
                    {
                        float x = top.x + Side() * (width * 0.5f + r.Range(1.5f, 4.5f));
                        float z = top.z + r.Range(-depth * 0.5f, depth * 0.5f);
                        float height = r.Range(8f, 14f);
                        float baseY = top.y - 6f;
                        Geo.Cylinder(c.Root, "Tree", V(x, baseY + height * 0.5f, z), r.Range(0.3f, 0.6f), height, c.Palette.Dark(r), collider: false);
                        for (int b = r.Range(1, 3); b > 0; b--)
                            Geo.Sphere(c.Root, "Canopy", V(x + r.Range(-1f, 1f), baseY + height + r.Range(-1f, 0.8f), z + r.Range(-1f, 1f)), r.Range(3f, 5f), c.Palette.Foliage(r));
                    }
                    break;

                case DomainId.HouseOfSecondDoors:
                {
                    // Repeated proportions: identical columns at an exact interval along both sides.
                    var material = c.Palette.Structure(r);
                    for (float z = top.z - depth * 0.5f + 1f; z <= top.z + depth * 0.5f - 0.5f; z += 3f)
                    foreach (float side in new[] { -1f, 1f })
                        Geo.Box(c.Root, "Column", V(top.x + side * (width * 0.5f + 0.7f), top.y + 1.5f, z), V(0.6f, 7f, 0.6f), material, collider: false);
                    break;
                }

                case DomainId.CityThatBorrowsDawn:
                    // Towers of weathered stone with copper caps, warm light spilling from the machinery.
                    for (int i = r.Range(2, 4); i > 0; i--)
                    {
                        float x = top.x + Side() * (width * 0.5f + r.Range(2f, 6f));
                        float z = top.z + r.Range(-depth * 0.5f, depth * 0.5f);
                        float height = r.Range(10f, 18f);
                        var basePos = V(x, top.y - 6f, z);
                        Geo.Box(c.Root, "Tower", basePos + V(0f, height * 0.5f, 0f), V(2.4f, height, 2.4f), c.Palette.Structure(r), collider: false);
                        Geo.Box(c.Root, "Copper Cap", basePos + V(0f, height + 0.6f, 0f), V(3f, 1.2f, 3f), c.Palette.Accent, collider: false);
                        Geo.Box(c.Root, "Lit Window", basePos + V(0f, height - 2f, -1.22f), V(0.8f, 1.2f, 0.05f), c.Palette.Glow, collider: false);
                    }
                    break;

                case DomainId.OrchardOfAlmosts:
                    // Hand-shaped trees bearing translucent fruit.
                    for (int i = r.Range(2, 4); i > 0; i--)
                    {
                        float x = top.x + Side() * (width * 0.5f + r.Range(1.5f, 4f));
                        float z = top.z + r.Range(-depth * 0.5f, depth * 0.5f);
                        var palm = V(x, top.y + r.Range(2.5f, 4f), z);
                        Geo.Cylinder(c.Root, "Trunk", palm - V(0f, 4f, 0f), 0.35f, 8f, c.Palette.Dark(r), collider: false);
                        for (int f = 0; f < 5; f++)
                        {
                            float spread = -50f + f * 25f;
                            var dir = Quaternion.Euler(0f, 0f, spread) * Vector3.up;
                            var finger = Geo.Cylinder(c.Root, "Branch Finger", palm + dir * 1.3f, 0.12f, 2.6f, c.Palette.Dark(r), collider: false);
                            finger.transform.rotation = Quaternion.FromToRotation(Vector3.up, dir);
                            Geo.Sphere(c.Root, "Almost-Fruit", palm + dir * 2.7f, 0.45f, c.Palette.AccentGlow);
                        }
                    }
                    break;

                case DomainId.SaltArchive:
                    // Salt formations and a few lamps used sparingly against the cold.
                    for (int i = r.Range(3, 6); i > 0; i--)
                    {
                        float x = top.x + Side() * (width * 0.5f + r.Range(1f, 4f));
                        float z = top.z + r.Range(-depth * 0.5f, depth * 0.5f);
                        float h = r.Range(1.5f, 5f);
                        Geo.Box(c.Root, "Salt Formation", V(x, top.y - 1f + h * 0.5f, z), V(r.Range(0.6f, 1.4f), h, r.Range(0.6f, 1.4f)), c.Palette.Structure(r), collider: false);
                    }
                    if (r.Chance(0.6f))
                        Geo.PointLight(c.Root, top + V(Side() * (width * 0.5f + 1f), 1.5f, 0f), c.Domain.Accent, 7f, 1.2f);
                    break;

                case DomainId.StairSea:
                    // Floating rock and water falling upward into the sky.
                    for (int i = r.Range(2, 4); i > 0; i--)
                    {
                        float x = top.x + Side() * (width * 0.5f + r.Range(3f, 8f));
                        float z = top.z + r.Range(-depth * 0.5f, depth * 0.5f);
                        Geo.Sphere(c.Root, "Floating Rock", V(x, top.y + r.Range(-4f, 6f), z), r.Range(2f, 5f), c.Palette.Dark(r));
                    }
                    if (r.Chance(0.7f))
                        Geo.Box(c.Root, "Rising Waterfall", V(top.x + Side() * (width * 0.5f + 6f), top.y + 4f, top.z), V(1.2f, 24f, 1.2f), c.Palette.Backdrop, collider: false);
                    break;

                case DomainId.Convergence:
                {
                    // Perfect symmetry: identical pale columns at exact intervals on both sides.
                    for (float z = top.z - depth * 0.5f + 1f; z <= top.z + depth * 0.5f - 0.5f; z += 2.5f)
                    foreach (float side in new[] { -1f, 1f })
                        Geo.Box(c.Root, "Identical Column", V(top.x + side * (width * 0.5f + 1f), top.y + 3f, z), V(0.5f, 8f, 0.5f), c.Palette.Quiet, collider: false);
                    break;
                }
            }
        }
    }
}
