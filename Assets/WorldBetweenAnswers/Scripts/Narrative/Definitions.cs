using System;
using UnityEngine;

namespace WorldBetweenAnswers
{
    public enum CharacterId { Veyra, Orren, Kest, Nhal, Iven }

    public enum DomainId
    {
        BellForest,
        HouseOfSecondDoors,
        CityThatBorrowsDawn,
        OrchardOfAlmosts,
        SaltArchive,
        StairSea,
        Convergence
    }

    public enum AbilityKind { AbsenceReading, Binding, BorrowedPatterns, EchoReconstruction, ProbabilitySight }
    public enum CameraMode { ThirdPerson, FirstPerson, TwoPointFiveD }
    public enum GameplayVerb { Investigate, Bind, Cross, Negotiate, Reconstruct, Evade }

    /// <summary>The dramatic principles from section 1 of the bible. Every mission conflict is built on one.</summary>
    public enum Principle
    {
        DutyVsCompassion,
        TruthVsMercy,
        FateVsFreeWill,
        DevotionVsIdentity,
        PrideVsResponsibility,
        JusticeVsRevenge,
        MemoryVsRenewal,
        SacrificeVsConsent,
        LoyaltyVsConscience,
        OrderVsFreedom
    }

    public static class LabelExtensions
    {
        public static string Label(this Principle principle)
        {
            var sides = principle.Sides();
            return sides[0] + " vs " + sides[1];
        }

        /// <summary>The two sides of a principle. A positive leaning favours the first.</summary>
        public static string[] Sides(this Principle principle)
        {
            switch (principle)
            {
                case Principle.DutyVsCompassion: return new[] { "Duty", "Compassion" };
                case Principle.TruthVsMercy: return new[] { "Truth", "Mercy" };
                case Principle.FateVsFreeWill: return new[] { "Fate", "Free Will" };
                case Principle.DevotionVsIdentity: return new[] { "Devotion", "Identity" };
                case Principle.PrideVsResponsibility: return new[] { "Pride", "Responsibility" };
                case Principle.JusticeVsRevenge: return new[] { "Justice", "Revenge" };
                case Principle.MemoryVsRenewal: return new[] { "Memory", "Renewal" };
                case Principle.SacrificeVsConsent: return new[] { "Sacrifice", "Consent" };
                case Principle.LoyaltyVsConscience: return new[] { "Loyalty", "Conscience" };
                case Principle.OrderVsFreedom: return new[] { "Order", "Freedom" };
                default: return new[] { principle.ToString(), "" };
            }
        }

        public static string Label(this CameraMode mode)
        {
            switch (mode)
            {
                case CameraMode.FirstPerson: return "first-person";
                case CameraMode.TwoPointFiveD: return "2.5D";
                default: return "third-person";
            }
        }

        public static bool IsPulse(this AbilityKind ability) =>
            ability == AbilityKind.AbsenceReading || ability == AbilityKind.EchoReconstruction || ability == AbilityKind.ProbabilitySight;
    }

    /// <summary>Fixed canon for a protagonist: beliefs, wound and gameplay identity never change between runs.</summary>
    public sealed class CharacterDefinition
    {
        public CharacterId Id;
        public string Name;
        public string Title;
        public string Belief;
        public string Strength;
        public string Weakness;
        public AbilityKind Ability;
        public string AbilityName;
        public string AbilityHint;
        /// <summary>The principles this character's arc is actually about. Conflicts outside these are never assigned to them.</summary>
        public Principle[] ArcTensions;
        public GameplayVerb[] SignatureVerbs;
        /// <summary>The companion whose values collide hardest with this character's.</summary>
        public CharacterId Rival;
        /// <summary>The character is not playable until the story knows this fact.</summary>
        public StoryFact? UnlockedBy;
        public string UnlockHint;
        public Color Color;
        public Color TrimColor;
    }

    public static class CharacterLibrary
    {
        public static readonly CharacterDefinition Veyra = new CharacterDefinition
        {
            Id = CharacterId.Veyra,
            Name = "Veyra",
            Title = "The Witness of Absence",
            Belief = "A truth concealed is a wrong waiting to happen.",
            Strength = "Notices details others overlook, and is willing to question powerful people.",
            Weakness = "Believes that revealing the truth is almost always the right thing to do.",
            Ability = AbilityKind.AbsenceReading,
            AbilityName = "Absence Reading",
            AbilityHint = "Press F to perceive what the Measure has removed. Missing routes and evidence take shape for a short time.",
            ArcTensions = new[] { Principle.TruthVsMercy, Principle.JusticeVsRevenge, Principle.LoyaltyVsConscience },
            SignatureVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Evade },
            Rival = CharacterId.Orren,
            Color = new Color(0.16f, 0.38f, 0.42f),
            TrimColor = new Color(0.78f, 0.72f, 0.58f)
        };

        public static readonly CharacterDefinition Orren = new CharacterDefinition
        {
            Id = CharacterId.Orren,
            Name = "Orren",
            Title = "The Oathwright",
            Belief = "A promise is meaningful only if keeping it costs something.",
            Strength = "Dependable and patient; endures hardships that others abandon.",
            Weakness = "Sometimes confuses keeping a promise with doing the right thing.",
            Ability = AbilityKind.Binding,
            AbilityName = "Binding",
            AbilityHint = "Press F near unstable architecture to bind it with a conditional vow. Break the condition and the binding fails.",
            ArcTensions = new[] { Principle.DutyVsCompassion, Principle.SacrificeVsConsent, Principle.TruthVsMercy },
            SignatureVerbs = new[] { GameplayVerb.Bind, GameplayVerb.Cross, GameplayVerb.Negotiate },
            Rival = CharacterId.Veyra,
            Color = new Color(0.42f, 0.32f, 0.24f),
            TrimColor = new Color(0.55f, 0.57f, 0.6f)
        };

        public static readonly CharacterDefinition Kest = new CharacterDefinition
        {
            Id = CharacterId.Kest,
            Name = "Kest",
            Title = "The Borrower of Faces",
            Belief = "People can survive almost anything if they learn to become what the moment requires.",
            Strength = "Perceptive, adaptable and unusually good at understanding what people need from one another.",
            Weakness = "Adapts so readily that it is difficult to know what they actually believe.",
            Ability = AbilityKind.BorrowedPatterns,
            AbilityName = "Borrowed Patterns",
            AbilityHint = "Press F while facing a creature or keeper to borrow its way of moving or behaving for a short time. Every pattern has limits.",
            ArcTensions = new[] { Principle.DevotionVsIdentity, Principle.TruthVsMercy, Principle.LoyaltyVsConscience },
            SignatureVerbs = new[] { GameplayVerb.Evade, GameplayVerb.Cross, GameplayVerb.Negotiate },
            Rival = CharacterId.Veyra,
            Color = new Color(0.46f, 0.22f, 0.38f),
            TrimColor = new Color(0.9f, 0.78f, 0.42f)
        };

        public static readonly CharacterDefinition Nhal = new CharacterDefinition
        {
            Id = CharacterId.Nhal,
            Name = "Nhal",
            Title = "The Keeper of Last Sounds",
            Belief = "No one should disappear without being remembered.",
            Strength = "Attentive, compassionate and willing to sit with grief when others would rather escape it.",
            Weakness = "Struggles to tell remembrance apart from the refusal to let go.",
            Ability = AbilityKind.EchoReconstruction,
            AbilityName = "Echo Reconstruction",
            AbilityHint = "Press F to reconstruct a temporary echo of what used to be here. Echoes are not always complete or accurate: compare them with what is physically still there.",
            ArcTensions = new[] { Principle.MemoryVsRenewal, Principle.DevotionVsIdentity, Principle.TruthVsMercy },
            SignatureVerbs = new[] { GameplayVerb.Reconstruct, GameplayVerb.Investigate },
            Rival = CharacterId.Iven,
            Color = new Color(0.24f, 0.27f, 0.45f),
            TrimColor = new Color(0.72f, 0.8f, 0.86f)
        };

        public static readonly CharacterDefinition Iven = new CharacterDefinition
        {
            Id = CharacterId.Iven,
            Name = "Iven",
            Title = "The Unchosen",
            Belief = "Preventing suffering is more important than preserving every possibility.",
            Strength = "Strategic, prepared and able to see danger long before others notice it.",
            Weakness = "Increasingly treats people as outcomes to be managed rather than individuals with the right to choose.",
            Ability = AbilityKind.ProbabilitySight,
            AbilityName = "Probability Sight",
            AbilityHint = "Press F to see how likely nearby structures are to hold. These are probabilities, not certainties.",
            ArcTensions = new[] { Principle.FateVsFreeWill, Principle.OrderVsFreedom, Principle.SacrificeVsConsent },
            SignatureVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Cross, GameplayVerb.Negotiate },
            Rival = CharacterId.Nhal,
            UnlockedBy = StoryFact.MeasureIdentified,
            UnlockHint = "Joins once the story learns what the Quiet is.",
            Color = new Color(0.55f, 0.56f, 0.58f),
            TrimColor = new Color(0.35f, 0.75f, 0.85f)
        };

        public static readonly CharacterDefinition[] All = { Veyra, Orren, Kest, Nhal, Iven };

        public static CharacterDefinition Get(CharacterId id) => All[(int)id];

        public static bool IsUnlocked(CharacterDefinition character, StoryState story) =>
            !character.UnlockedBy.HasValue || story.Knows(character.UnlockedBy.Value);
    }

    /// <summary>A domain: a physical law, a dilemma, the verbs and camera modes it supports, and its visual grammar.</summary>
    public sealed class DomainDefinition
    {
        public DomainId Id;
        public string Name;
        public string Law;
        public string Dilemma;
        public GameplayVerb[] SupportedVerbs;
        public CameraMode[] SupportedCameraModes;
        /// <summary>The module that represents this domain when the route to the Convergence passes through its echo.</summary>
        public ModuleKind SignatureModule;
        /// <summary>Connecting modules the generator may place between mission beats.</summary>
        public ModuleKind[] Fillers;

        public Color Ground;
        public Color Structure;
        public Color Accent;
        public Color Fog;
        public Color Ambient;
        public Color LightColor;
        public float LightIntensity;
        public Vector3 LightEuler;
        public float FogDensity;
        public float MusicRootHz;

        public bool IsRegular => Id != DomainId.Convergence;
        public bool SupportsCamera(CameraMode mode) => Array.IndexOf(SupportedCameraModes, mode) >= 0;
    }

    public static class DomainLibrary
    {
        static readonly CameraMode[] AllModes = { CameraMode.ThirdPerson, CameraMode.FirstPerson, CameraMode.TwoPointFiveD };

        public static readonly DomainDefinition BellForest = new DomainDefinition
        {
            Id = DomainId.BellForest,
            Name = "The Bell Forest",
            Law = "Promises are physical. A kept promise rings clear from a bell hidden in the trees; a broken one sounds a discord that bends the paths around it.",
            Dilemma = "Is a promise still sacred when keeping it causes more harm than breaking it?",
            SupportedVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Bind, GameplayVerb.Cross, GameplayVerb.Evade, GameplayVerb.Negotiate },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.BellGrove,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Ramp, ModuleKind.Steps, ModuleKind.BellGrove },
            Ground = new Color(0.24f, 0.31f, 0.21f),
            Structure = new Color(0.30f, 0.31f, 0.32f),
            Accent = new Color(0.62f, 0.47f, 0.27f),
            Fog = new Color(0.52f, 0.58f, 0.56f),
            Ambient = new Color(0.36f, 0.41f, 0.39f),
            LightColor = new Color(0.86f, 0.89f, 0.80f),
            LightIntensity = 0.85f,
            LightEuler = new Vector3(35f, -40f, 0f),
            FogDensity = 0.03f,
            MusicRootHz = 110f
        };

        public static readonly DomainDefinition HouseOfSecondDoors = new DomainDefinition
        {
            Id = DomainId.HouseOfSecondDoors,
            Name = "The House of Second Doors",
            Law = "Every door opens onto a decision someone avoided. The house rebuilds itself around whichever account you accept.",
            Dilemma = "Is it better to preserve a painful truth, or to keep living in the peace built by avoiding it?",
            SupportedVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Negotiate, GameplayVerb.Cross },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.InvestigationRoom,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Ramp, ModuleKind.Steps },
            Ground = new Color(0.27f, 0.20f, 0.15f),
            Structure = new Color(0.60f, 0.56f, 0.50f),
            Accent = new Color(0.86f, 0.63f, 0.33f),
            Fog = new Color(0.16f, 0.14f, 0.13f),
            Ambient = new Color(0.26f, 0.23f, 0.21f),
            LightColor = new Color(1f, 0.86f, 0.66f),
            LightIntensity = 0.5f,
            LightEuler = new Vector3(60f, 30f, 0f),
            FogDensity = 0.04f,
            MusicRootHz = 98f
        };

        public static readonly DomainDefinition CityThatBorrowsDawn = new DomainDefinition
        {
            Id = DomainId.CityThatBorrowsDawn,
            Name = "The City That Borrows Dawn",
            Law = "Dawn does not rise here by itself. It is carried from tower to tower by mechanisms powered by the memories the citizens are willing to acknowledge.",
            Dilemma = "Would revealing the complete account repair the city, or destroy the fragile peace built around its simplified history?",
            SupportedVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Cross, GameplayVerb.Negotiate },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.DawnRelay,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Ramp, ModuleKind.Ramp },
            Ground = new Color(0.42f, 0.40f, 0.37f),
            Structure = new Color(0.52f, 0.47f, 0.42f),
            Accent = new Color(0.74f, 0.46f, 0.26f),
            Fog = new Color(0.55f, 0.60f, 0.68f),
            Ambient = new Color(0.38f, 0.42f, 0.48f),
            LightColor = new Color(1f, 0.84f, 0.68f),
            LightIntensity = 0.75f,
            LightEuler = new Vector3(12f, 60f, 0f),
            FogDensity = 0.025f,
            MusicRootHz = 130.8f
        };

        public static readonly DomainDefinition OrchardOfAlmosts = new DomainDefinition
        {
            Id = DomainId.OrchardOfAlmosts,
            Name = "The Orchard of Almosts",
            Law = "Every tree bears the fruit of a choice that someone never made. Its branches are paths through the versions of history that did not happen.",
            Dilemma = "If you could recover the life you wanted, would you return to it, even if it meant abandoning the life you have now?",
            SupportedVerbs = new[] { GameplayVerb.Cross, GameplayVerb.Investigate, GameplayVerb.Evade, GameplayVerb.Reconstruct },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.BranchFork,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Steps, ModuleKind.Ramp },
            Ground = new Color(0.30f, 0.36f, 0.20f),
            Structure = new Color(0.36f, 0.28f, 0.22f),
            Accent = new Color(0.86f, 0.55f, 0.36f),
            Fog = new Color(0.62f, 0.62f, 0.50f),
            Ambient = new Color(0.45f, 0.44f, 0.35f),
            LightColor = new Color(1f, 0.93f, 0.75f),
            LightIntensity = 0.9f,
            LightEuler = new Vector3(40f, 120f, 0f),
            FogDensity = 0.02f,
            MusicRootHz = 146.8f
        };

        public static readonly DomainDefinition SaltArchive = new DomainDefinition
        {
            Id = DomainId.SaltArchive,
            Name = "The Salt Archive",
            Law = "The sea preserves the memories of forgotten things. When the tide recedes, old conversations are left behind as sounds trapped in the salt.",
            Dilemma = "Should every memory be preserved simply because it once existed?",
            SupportedVerbs = new[] { GameplayVerb.Investigate, GameplayVerb.Reconstruct, GameplayVerb.Cross },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.TideWalk,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Ramp },
            Ground = new Color(0.55f, 0.53f, 0.48f),
            Structure = new Color(0.68f, 0.66f, 0.62f),
            Accent = new Color(0.95f, 0.70f, 0.40f),
            Fog = new Color(0.18f, 0.22f, 0.26f),
            Ambient = new Color(0.22f, 0.27f, 0.30f),
            LightColor = new Color(0.70f, 0.80f, 0.90f),
            LightIntensity = 0.5f,
            LightEuler = new Vector3(25f, -120f, 0f),
            FogDensity = 0.035f,
            MusicRootHz = 87.3f
        };

        public static readonly DomainDefinition StairSea = new DomainDefinition
        {
            Id = DomainId.StairSea,
            Name = "The Stair-Sea",
            Law = "The sea climbs into the sky. An object weighs as much as it is remembered, and the forgotten begin to float away.",
            Dilemma = "If the world recognises you only through the identity others give you, how do you prove you are more than that identity?",
            SupportedVerbs = new[] { GameplayVerb.Cross, GameplayVerb.Evade, GameplayVerb.Negotiate, GameplayVerb.Investigate },
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.DriftIslands,
            Fillers = new[] { ModuleKind.Steps, ModuleKind.Steps },
            Ground = new Color(0.35f, 0.36f, 0.38f),
            Structure = new Color(0.45f, 0.45f, 0.47f),
            Accent = new Color(0.82f, 0.76f, 0.60f),
            Fog = new Color(0.62f, 0.72f, 0.82f),
            Ambient = new Color(0.48f, 0.55f, 0.62f),
            LightColor = new Color(1f, 0.97f, 0.90f),
            LightIntensity = 1f,
            LightEuler = new Vector3(50f, 10f, 0f),
            FogDensity = 0.012f,
            MusicRootHz = 123.5f
        };

        public static readonly DomainDefinition Convergence = new DomainDefinition
        {
            Id = DomainId.Convergence,
            Name = "The Convergence",
            Law = "Every domain's law meets here, and none of them is allowed to win. This is where the Measure was made.",
            Dilemma = "Can you build a world that survives disagreement without eliminating the freedom to disagree?",
            SupportedVerbs = (GameplayVerb[])Enum.GetValues(typeof(GameplayVerb)),
            SupportedCameraModes = AllModes,
            SignatureModule = ModuleKind.Altar,
            Fillers = new[] { ModuleKind.Steps },
            Ground = new Color(0.78f, 0.78f, 0.80f),
            Structure = new Color(0.85f, 0.85f, 0.88f),
            Accent = new Color(0.95f, 0.85f, 0.55f),
            Fog = new Color(0.82f, 0.84f, 0.88f),
            Ambient = new Color(0.70f, 0.72f, 0.75f),
            LightColor = new Color(1f, 1f, 0.97f),
            LightIntensity = 1f,
            LightEuler = new Vector3(70f, 0f, 0f),
            FogDensity = 0.02f,
            MusicRootHz = 110f
        };

        public static readonly DomainDefinition[] All =
        {
            BellForest, HouseOfSecondDoors, CityThatBorrowsDawn, OrchardOfAlmosts, SaltArchive, StairSea, Convergence
        };

        public static DomainDefinition Get(DomainId id) => All[(int)id];
    }
}
