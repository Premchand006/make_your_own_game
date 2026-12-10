using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Everything needed to rebuild a run exactly: the seed, the forced options and the story state
    /// the run started from. The events list is a log of what the player did, for debugging.
    /// </summary>
    [Serializable]
    public sealed class RunRecord
    {
        public int seed;
        public string forcedProtagonist = "";
        public string forcedDomain = "";
        public StoryStateData startingStory;

        public string protagonist;
        public string domain;
        public string missionTemplate;
        public string revelation;
        public string startedUtc;
        public string outcome = "";
        public List<string> compilerReport = new List<string>();
        public List<string> generatorLog = new List<string>();
        public List<string> events = new List<string>();
    }

    /// <summary>The inputs of a run. Same request, same world, same mission.</summary>
    public sealed class LaunchRequest
    {
        public int Seed;
        public CharacterId? Protagonist;
        public DomainId? Domain;
        /// <summary>Story state to start from. Null loads the saved story progress.</summary>
        public StoryStateData Story;

        public static LaunchRequest FromRecord(RunRecord record) => new LaunchRequest
        {
            Seed = record.seed,
            Protagonist = Enum.TryParse(record.forcedProtagonist, out CharacterId c) ? c : (CharacterId?)null,
            Domain = Enum.TryParse(record.forcedDomain, out DomainId d) ? d : (DomainId?)null,
            Story = record.startingStory
        };
    }

    /// <summary>Writes run records to persistentDataPath/runs so any run can be replayed and debugged.</summary>
    public static class SeedReplay
    {
        public static string Folder => Path.Combine(Application.persistentDataPath, "runs");
        static string LatestPath => Path.Combine(Folder, "latest.json");

        public static void Save(RunRecord record)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string json = JsonUtility.ToJson(record, true);
                File.WriteAllText(Path.Combine(Folder, $"run_{record.startedUtc}_seed{record.seed}.json"), json);
                File.WriteAllText(LatestPath, json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SeedReplay] Could not save the run record: {e.Message}");
            }
        }

        public static RunRecord LoadLatest()
        {
            if (!File.Exists(LatestPath)) return null;
            try
            {
                return JsonUtility.FromJson<RunRecord>(File.ReadAllText(LatestPath));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SeedReplay] Could not read the last run record: {e.Message}");
                return null;
            }
        }
    }
}
