using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A domain's constrained material palette. Procedural assembly may pick between a few close
    /// variants of each authored colour, but never invents colours outside the domain's grammar.
    /// Materials are cloned from the primitive default material, so this works in the built-in
    /// render pipeline and in URP without shader lookups.
    /// </summary>
    public sealed class MaterialPalette
    {
        public static readonly Color QuietColor = new Color(0.86f, 0.87f, 0.89f);

        readonly Material _template;
        readonly Material[] _ground, _structure, _dark, _foliage;

        public Material Accent { get; }
        public Material Quiet { get; }
        public Material Glow { get; }
        public Material Backdrop { get; }
        public Material Void { get; }
        public Material Spent { get; }
        /// <summary>Translucent-looking fruit, lamps and other small light sources in the domain's accent colour.</summary>
        public Material AccentGlow { get; }
        /// <summary>A reconstructed echo, and a misremembered one that is almost, but not quite, the same.</summary>
        public Material Echo { get; }
        public Material EchoFalse { get; }
        public Material Mirror { get; }
        public Material Water { get; }

        public MaterialPalette(DomainDefinition domain)
        {
            var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _template = probe.GetComponent<Renderer>().sharedMaterial;
            probe.SetActive(false);
            Object.Destroy(probe);

            _ground = Variants(domain.Ground, 0.08f);
            _structure = Variants(domain.Structure, 0.2f);
            _dark = Variants(domain.Structure * 0.42f, 0.1f);
            _foliage = Variants(domain.Ground * 0.8f, 0.05f);

            Accent = Make(domain.Accent, 0.55f);
            Quiet = Make(QuietColor, 0.05f);
            Glow = MakeEmissive(domain.LightColor, 1.4f);
            Backdrop = MakeEmissive(Color.Lerp(domain.Fog, Color.white, 0.25f), 0.7f);
            Void = Make(new Color(0.03f, 0.03f, 0.035f), 0f);
            Spent = Make(domain.Accent * 0.35f, 0.1f);
            AccentGlow = MakeEmissive(domain.Accent, 0.6f);
            Echo = MakeEmissive(new Color(0.55f, 0.68f, 0.85f), 0.45f);
            EchoFalse = MakeEmissive(new Color(0.58f, 0.68f, 0.82f), 0.55f);
            Mirror = Make(new Color(0.85f, 0.88f, 0.92f), 0.95f);
            Water = Make(Color.Lerp(domain.Fog, new Color(0.05f, 0.12f, 0.16f), 0.6f), 0.9f);
        }

        public Material Ground(DeterministicRandom rng) => _ground[rng.Range(0, _ground.Length)];
        public Material Structure(DeterministicRandom rng) => _structure[rng.Range(0, _structure.Length)];
        public Material Dark(DeterministicRandom rng) => _dark[rng.Range(0, _dark.Length)];
        public Material Foliage(DeterministicRandom rng) => _foliage[rng.Range(0, _foliage.Length)];

        public Material Make(Color color, float smoothness = 0.15f)
        {
            color.a = 1f;
            var material = new Material(_template) { name = $"WBA {ColorUtility.ToHtmlStringRGB(color)}", color = color };
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        public Material MakeEmissive(Color color, float intensity)
        {
            var material = Make(color, 0f);
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color * intensity);
            return material;
        }

        Material[] Variants(Color color, float smoothness) => new[]
        {
            Make(color * 0.94f, smoothness),
            Make(color, smoothness),
            Make(color * 1.06f, smoothness)
        };
    }
}
