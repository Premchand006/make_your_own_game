using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Synthesised placeholder audio, so the prototype needs no imported sound files.</summary>
    public static class ProceduralAudio
    {
        static readonly Dictionary<int, AudioClip> BellCache = new Dictionary<int, AudioClip>();

        // Inharmonic partials give a bell-like timbre: hum, prime, minor-third tierce, quint, nominal...
        static readonly float[] Partials = { 0.5f, 1f, 1.19f, 1.5f, 2f, 2.74f, 3.76f };
        static readonly float[] Amplitudes = { 0.35f, 1f, 0.45f, 0.3f, 0.28f, 0.18f, 0.1f };
        static readonly float[] Decays = { 0.5f, 0.9f, 1.3f, 1.6f, 2.2f, 3.1f, 4.2f };

        /// <summary>
        /// A kept promise rings clear. A broken promise adds a beating near-unison and a tritone,
        /// so the player can hear which bell is wrong before reading anything.
        /// </summary>
        public static AudioClip Bell(float frequency, bool discordant)
        {
            int key = Mathf.RoundToInt(frequency * 10f) * 2 + (discordant ? 1 : 0);
            if (BellCache.TryGetValue(key, out var cached) && cached != null) return cached;

            const int sampleRate = 44100;
            const float seconds = 3f;
            int count = (int)(sampleRate * seconds);
            var data = new float[count];
            float twoPi = 2f * Mathf.PI;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float s = 0f;
                for (int p = 0; p < Partials.Length; p++)
                    s += Amplitudes[p] * Mathf.Exp(-Decays[p] * t) * Mathf.Sin(twoPi * frequency * Partials[p] * t);

                if (discordant)
                {
                    s += 0.5f * Mathf.Exp(-1.1f * t) * Mathf.Sin(twoPi * frequency * 1.06f * t);
                    s += 0.4f * Mathf.Exp(-1.4f * t) * Mathf.Sin(twoPi * frequency * 1.414f * t);
                }

                float attack = Mathf.Min(1f, t * 300f);
                data[i] = s * attack * 0.16f;
            }

            var clip = AudioClip.Create(discordant ? "Bell (broken promise)" : "Bell (kept promise)", count, 1, sampleRate, false);
            clip.SetData(data, 0);
            BellCache[key] = clip;
            return clip;
        }
    }
}
