using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>Player settings, stored in PlayerPrefs.</summary>
    public static class GameSettings
    {
        const string Prefix = "WorldBetweenAnswers.";
        const float BaseMusicVolume = 0.045f;

        public static float MouseSensitivity = 2.2f;
        public static bool InvertY;
        public static float MasterVolume = 1f;
        public static float MusicVolume = 1f;

        public static void Load()
        {
            MouseSensitivity = PlayerPrefs.GetFloat(Prefix + "MouseSensitivity", 2.2f);
            InvertY = PlayerPrefs.GetInt(Prefix + "InvertY", 0) == 1;
            MasterVolume = PlayerPrefs.GetFloat(Prefix + "MasterVolume", 1f);
            MusicVolume = PlayerPrefs.GetFloat(Prefix + "MusicVolume", 1f);
            Apply();
        }

        public static void Save()
        {
            PlayerPrefs.SetFloat(Prefix + "MouseSensitivity", MouseSensitivity);
            PlayerPrefs.SetInt(Prefix + "InvertY", InvertY ? 1 : 0);
            PlayerPrefs.SetFloat(Prefix + "MasterVolume", MasterVolume);
            PlayerPrefs.SetFloat(Prefix + "MusicVolume", MusicVolume);
            PlayerPrefs.Save();
            Apply();
        }

        public static void Apply()
        {
            AudioListener.volume = MasterVolume;
            if (AmbientScore.Instance != null) AmbientScore.Instance.volume = BaseMusicVolume * MusicVolume;
        }
    }
}
