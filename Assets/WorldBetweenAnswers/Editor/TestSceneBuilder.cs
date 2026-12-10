using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WorldBetweenAnswers.EditorTools
{
    /// <summary>
    /// Creates the pre-configured test scene the first time the project is opened, and adds a
    /// "World Between Answers" menu. The scene holds only a light, a camera and the GameBootstrap,
    /// because the world itself is generated from the seed when you press Play.
    /// </summary>
    [InitializeOnLoad]
    public static class TestSceneBuilder
    {
        public const string ScenePath = "Assets/WorldBetweenAnswers/Scenes/TestScene.unity";
        const string AutoBuiltKey = "WorldBetweenAnswers.TestSceneAutoBuilt";

        static TestSceneBuilder()
        {
            EditorApplication.delayCall += BuildOnFirstOpen;
        }

        static void BuildOnFirstOpen()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (File.Exists(ScenePath) || SessionState.GetBool(AutoBuiltKey, false)) return;
            SessionState.SetBool(AutoBuiltKey, true);
            BuildTestScene();
        }

        [MenuItem("World Between Answers/Build Test Scene", priority = 0)]
        public static void BuildTestScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            var cameraGo = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(0f, 3f, -6f);

            new GameObject("Game").AddComponent<GameBootstrap>();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath) ?? "Assets");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Selection.activeGameObject = GameObject.Find("Game");
            Debug.Log($"[World Between Answers] Test scene created at {ScenePath}. Press Play to generate an expedition. Select 'Game' to set a seed or force a protagonist or domain.");
        }

        [MenuItem("World Between Answers/Open Test Scene", priority = 1)]
        public static void OpenTestScene()
        {
            if (!File.Exists(ScenePath))
            {
                BuildTestScene();
                return;
            }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("World Between Answers/Reset Story Progress", priority = 20)]
        public static void ResetStory()
        {
            StoryState.DeleteSave();
            Debug.Log("[World Between Answers] Story progress reset. The next run starts in Act I.");
        }

        [MenuItem("World Between Answers/Open Run Records Folder", priority = 21)]
        public static void OpenRunRecords()
        {
            Directory.CreateDirectory(SeedReplay.Folder);
            EditorUtility.RevealInFinder(SeedReplay.Folder);
        }

        static void AddToBuildSettings(string path)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == path)) return;
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
