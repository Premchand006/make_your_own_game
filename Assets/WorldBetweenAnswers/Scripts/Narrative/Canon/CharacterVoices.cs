using System.Collections.Generic;

namespace WorldBetweenAnswers
{
    public enum BarkEvent { Arrival, Quiet, Evidence, Ability, Fall, Counterproof }

    public struct DialogueLine
    {
        public string Speaker;
        public string Text;

        public DialogueLine(string speaker, string text)
        {
            Speaker = speaker;
            Text = text;
        }
    }

    /// <summary>Authored lines for companions, the final confrontation and the epilogue.</summary>
    public static class CharacterVoices
    {
        static readonly Dictionary<CharacterId, string[]> Barks = new Dictionary<CharacterId, string[]>
        {
            // Order follows BarkEvent: Arrival, Quiet, Evidence, Ability, Fall, Counterproof.
            {
                CharacterId.Veyra, new[]
                {
                    "A door that shouldn't exist. Someone wanted us to find this, or very much didn't.",
                    "Everything here agrees. That's how I know something's wrong.",
                    "That's not in the official account. Of course it isn't.",
                    "Whatever you just did, do it again when I'm watching.",
                    "Careful. I'd rather not write that report.",
                    "Before you decide: who has to live with it?"
                }
            },
            {
                CharacterId.Orren, new[]
                {
                    "We came through. Whatever we promise here, we keep.",
                    "Repaired, every stone of it. Nobody asked the stones.",
                    "Someone kept this when they were told to forget. That's a kind of oath.",
                    "Steady. Whatever it costs, I'll carry half.",
                    "Up. Again. We don't stop at the first break.",
                    "Whatever you choose, I'll stand next to it."
                }
            },
            {
                CharacterId.Kest, new[]
                {
                    "New world, new rules. Give me a minute to learn the accent.",
                    "Everyone here has the same face. Worst party I've ever been to.",
                    "Two people tell that story. This is the third version. Interesting.",
                    "Neat trick. I'm stealing it. Not really. Maybe.",
                    "Oof. Do it with more style next time.",
                    "Whatever we say next, let's say the same thing to everyone. For once."
                }
            },
            {
                CharacterId.Nhal, new[]
                {
                    "Listen. Something here used to sound different.",
                    "The music lost its second voice. I keep waiting for it to come back.",
                    "Someone remembered this. Hold it gently.",
                    "There, did you hear it? Something remembered you.",
                    "You're still here. Good. Stay here.",
                    "Whatever we choose, someone will remember it differently. Let them."
                }
            },
            {
                CharacterId.Iven, new[]
                {
                    "I've seen eleven ways this expedition ends. Most of them are fine. Most.",
                    "This is what it wants everywhere. It's so calm. I hate that it's calm.",
                    "That changes the odds. Not in the direction I expected.",
                    "I didn't predict that. Do it again.",
                    "That was a forty percent chance. I should have said.",
                    "I can show you the likeliest outcome. I won't choose it for you. I'm trying not to."
                }
            }
        };

        public static string Bark(CharacterId speaker, BarkEvent bark) => Barks[speaker][(int)bark];

        /// <summary>Iven, as companion, forbidding the risky option.</summary>
        public const string IvenOverride = "I've seen where that leads. I won't let you choose it.";
        public const string IvenYields = "...Fine. It's your choice. It was always your choice. I'm still learning that.";

        // ------------------------------------------------------------------ The final confrontation

        public static List<DialogueLine> MeasureOpening() => new List<DialogueLine>
        {
            new DialogueLine("The Measure", "I am the Measure. I was made so that no one would suffer for a mistake again."),
            new DialogueLine("The Measure", "Every tragedy began with a possibility someone could have avoided. Every war began with a decision that could have been prevented. I removed the possibilities. I prevented the decisions."),
            new DialogueLine("The Measure", "You carry contradictions into my presence. Set them down, if you must. I will show you that they cannot all be true.")
        };

        static readonly Dictionary<CharacterId, string> Rebuttals = new Dictionary<CharacterId, string>
        {
            { CharacterId.Veyra, "They don't all have to be true. They all have to be heard. You were never protecting the truth. You were protecting the silence after it." },
            { CharacterId.Orren, "You kept your promise to prevent suffering by breaking every promise anyone else ever made. A vow no one else can renegotiate isn't a vow. It's a cage." },
            { CharacterId.Kest, "I spent my life telling people different stories so they wouldn't fight. It worked, until it didn't. You're me, if I'd never stopped." },
            { CharacterId.Nhal, "You took their memories to spare them grief. But grief is how the living keep the dead. You didn't end their suffering. You ended them twice." },
            { CharacterId.Iven, "You made me from futures you threw away. I have your sight, and I'm telling you: reducing uncertainty never gave either of us the right to own anyone's life." }
        };

        static readonly Dictionary<CharacterId, string> CompanionStands = new Dictionary<CharacterId, string>
        {
            { CharacterId.Veyra, "It's listening. That has never happened before." },
            { CharacterId.Orren, "Whatever we choose, we choose it together, and we stay for what comes after." },
            { CharacterId.Kest, "For once, everyone in the room is saying exactly what they mean." },
            { CharacterId.Nhal, "I can hear them. Every voice it took. They're still here." },
            { CharacterId.Iven, "I can't see what happens next. Good." }
        };

        public static List<DialogueLine> MeasureReckoning(CharacterDefinition protagonist, CharacterDefinition companion, int counterproofs) => new List<DialogueLine>
        {
            new DialogueLine("The Measure", $"{counterproofs} accounts that contradict one another, and contradict me. These cannot all be true."),
            new DialogueLine(protagonist.Name, Rebuttals[protagonist.Id]),
            new DialogueLine(companion.Name, CompanionStands[companion.Id]),
            new DialogueLine("The Measure", "Then tell me how a world survives disagreement without me.")
        };

        // ------------------------------------------------------------------ Epilogue

        static readonly Dictionary<CharacterId, string[]> Epilogues = new Dictionary<CharacterId, string[]>
        {
            { CharacterId.Veyra, new[] { "Veyra keeps records again, and publishes them with the names of everyone who disagreed.", "Veyra travels alone, collecting accounts no one else wants to hear." } },
            { CharacterId.Orren, new[] { "Orren tends the floodgates of three domains, and renegotiates every oath once a year with everyone it binds.", "Orren still keeps his promises, but he makes fewer of them, and he makes them alone." } },
            { CharacterId.Kest, new[] { "Kest still changes their voice for every room, but now they tell people when they're doing it.", "Kest drifts between the domains, never quite saying what they believe." } },
            { CharacterId.Nhal, new[] { "Nhal opens the Salt Archive to anyone who wants to remember, and lets the tide take what is ready to go.", "Nhal guards the voices they keep, and listens to fewer new ones." } },
            { CharacterId.Iven, new[] { "Iven teaches the domains to read probabilities as warnings, never as verdicts.", "Iven watches the futures alone, and tells no one what he sees." } }
        };

        public static string Epilogue(CharacterId id, bool close) => Epilogues[id][close ? 0 : 1];

        public static string LeaningSummary(StoryState story)
        {
            Principle strongest = Principle.TruthVsMercy;
            int magnitude = 0;
            foreach (Principle p in System.Enum.GetValues(typeof(Principle)))
            {
                int value = story.Leaning(p);
                if (System.Math.Abs(value) > System.Math.Abs(magnitude))
                {
                    magnitude = value;
                    strongest = p;
                }
            }
            if (magnitude == 0) return "Across your expeditions, you held every principle in tension. No single answer won.";
            var sides = strongest.Sides();
            return magnitude > 0
                ? $"Across your expeditions, you leaned toward {sides[0]} over {sides[1]}."
                : $"Across your expeditions, you leaned toward {sides[1]} over {sides[0]}.";
        }
    }
}
