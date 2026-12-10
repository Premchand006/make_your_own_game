using System;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// A small generative score: a melody, a counter-melody and a drone. Inside the Quiet the
    /// counter-melody fades out and the melody collapses into one repeating phrase, as the bible
    /// describes. Must sit on the GameObject with the AudioListener so OnAudioFilterRead runs on the mix.
    /// </summary>
    [RequireComponent(typeof(AudioListener))]
    public sealed class AmbientScore : MonoBehaviour
    {
        public static AmbientScore Instance { get; private set; }

        [Range(0f, 0.2f)] public float volume = 0.045f;
        public float noteLength = 1.7f;

        static readonly int[] Phrase = { 0, 3, 5, 7, 5, 3, 10, 7 };
        static readonly int[] Counter = { 12, 10, 7, 12, 15, 12, 10, 14 };

        double _sampleRate;
        double _clock;
        float _quiet;
        volatile float _quietShared;
        volatile float _rootHz = 110f;

        void Awake()
        {
            Instance = this;
            _sampleRate = AudioSettings.outputSampleRate;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Configure(float rootHz) => _rootHz = rootHz;

        void Update()
        {
            var game = GameBootstrap.Instance;
            bool inQuiet = game != null && game.Player != null && QuietField.Contains(game.Player.transform.position + Vector3.up);
            _quiet = Mathf.MoveTowards(_quiet, inQuiet ? 1f : 0f, Time.deltaTime * 0.6f);
            _quietShared = _quiet;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (_sampleRate <= 0) return;
            float quiet = _quietShared;
            double root = _rootHz;
            double dt = 1.0 / _sampleRate;
            double len = noteLength;
            double gain = volume;

            for (int i = 0; i < data.Length; i += channels)
            {
                double t = _clock;
                _clock += dt;

                int step = (int)(t / len);
                double local = t - step * len;
                int index = quiet > 0.5f ? step % 2 : step % Phrase.Length;
                double f1 = root * Math.Pow(2.0, Phrase[index] / 12.0);
                double env1 = Math.Min(local * 6.0, 1.0) * Math.Exp(-local * 1.4);

                double shifted = t + len * 0.5;
                int counterStep = (int)(shifted / len);
                double counterLocal = shifted - counterStep * len;
                double f2 = root * Math.Pow(2.0, Counter[counterStep % Counter.Length] / 12.0);
                double env2 = Math.Min(counterLocal * 6.0, 1.0) * Math.Exp(-counterLocal * 1.8);

                double s = Math.Sin(2.0 * Math.PI * f1 * t) * env1
                         + 0.25 * Math.Sin(4.0 * Math.PI * f1 * t) * env1
                         + (1.0 - quiet) * 0.55 * Math.Sin(2.0 * Math.PI * f2 * t) * env2
                         + 0.35 * Math.Sin(Math.PI * root * t);

                float v = (float)(s * gain);
                for (int c = 0; c < channels; c++) data[i + c] += v;
            }
        }
    }
}
