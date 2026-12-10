using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Act V: the heart of the Convergence, where the Measure waits.</summary>
    public static partial class ModuleRecipes
    {
        static void BuildFinalArena(ModuleContext c)
        {
            var e = c.Entry;
            const float size = 36f, socketRadius = 11f;
            c.Floor("Approach", e + V(0f, 0f, 1f), 6f, 2f, c.Palette.Ground(c.Rng));
            var center = e + V(0f, 0f, size * 0.5f + 2f);
            c.Floor("Arena Floor", center, size, size, c.Palette.Ground(c.Rng));

            // The Measure: perfectly symmetrical, perfectly still, with a halo that never stops turning.
            Geo.Box(c.Root, "The Measure", center + V(0f, 6f, 0f), V(2f, 12f, 2f), c.Palette.Quiet);
            var halo = new GameObject("Halo").transform;
            halo.SetParent(c.Root, false);
            halo.position = center + V(0f, 9f, 0f);
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 15f;
                Geo.Box(halo, "Halo Segment", halo.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 3.5f, V(0.35f, 0.35f, 1f), c.Palette.Quiet, collider: false)
                    .transform.rotation = Quaternion.Euler(0f, angle, 0f);
            }

            var arenaGo = new GameObject("Arena");
            arenaGo.transform.SetParent(c.Root, false);
            var arena = arenaGo.AddComponent<ArenaDirector>();
            arena.Init(center, size * 0.5f - 1f, c.Palette.Quiet, halo);

            // One socket for each domain the player changed. Each holds that domain's Counterproof.
            var domains = c.Plan.CounterproofDomains;
            int sockets = Mathf.Max(3, domains.Count);
            for (int i = 0; i < sockets; i++)
            {
                var domain = DomainLibrary.Get(i < domains.Count ? domains[i] : c.Plan.Domain.Id);
                float angle = 180f + i * 360f / sockets;
                var pos = center + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * socketRadius;
                var palette = c.World.PaletteFor(domain);
                var pedestal = Geo.Box(c.Root, $"Socket: {domain.Name}", pos + V(0f, 0.6f, 0f), V(1.2f, 1.2f, 1.2f), palette.Structure(c.Rng));
                Geo.Box(c.Root, "Socket Mark", pos + V(0f, 0.02f, 0f), V(2.2f, 0.04f, 2.2f), palette.Accent, collider: false);
                var socket = pedestal.AddComponent<CounterproofSocket>();
                socket.Init(arena, domain, palette.Accent);
                arena.AddSocket(socket);
            }

            // Identical columns ring the arena: the Measure's idea of a perfect world.
            for (int i = 0; i < 28; i++)
            {
                float angle = i * 360f / 28f;
                Geo.Box(c.Root, "Identical Column", center + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (size * 0.5f + 1f) + V(0f, 3f, 0f), V(0.6f, 8f, 0.6f), c.Palette.Quiet, collider: false);
            }

            c.World.Arena = arena;
            c.SafePoint = e + V(0f, 0f, 1f);
            c.Exit = e + V(0f, 0f, size + 2f);
            c.SetModes(CameraMode.ThirdPerson, CameraMode.ThirdPerson);
            c.Module.Summary = $"The heart of the Convergence. {sockets} sockets for Counterproofs, and the Quiet pressing outward in waves.";
        }
    }
}
