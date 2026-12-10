using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Entry point of the game. Shows the title screen, then for each expedition it compiles a
    /// mission from the seed and story state, generates and validates the world, and spawns the
    /// protagonist and companion with the domain's atmosphere. It also handles respawning,
    /// replaying a seed, new expeditions and returning to the title. Put it on one GameObject in
    /// the scene; the TestScene builder does this for you.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Start-up")]
        [Tooltip("Skip the title screen and start an expedition straight away with the settings below.")]
        public bool skipTitleScreen = false;

        [Header("Run (used when the title screen is skipped)")]
        [Tooltip("Seed for the expedition. 0 picks a new random seed every time you press Play.")]
        public int seed = 0;
        [Tooltip("Rebuild the most recent run exactly (seed, overrides and starting story state) from its run record.")]
        public bool replayLastRun = false;
        [Tooltip("Ignore saved story progress and start from Act I.")]
        public bool resetStoryOnStart = false;

        [Header("Overrides for testing")]
        public bool forceProtagonist = false;
        public CharacterId protagonist = CharacterId.Veyra;
        public bool forceDomain = false;
        public DomainId domain = DomainId.BellForest;

        public PlayerController Player { get; private set; }
        public PlayerInteractor Interactor { get; private set; }
        public PlayerAbilities Abilities { get; private set; }
        public CompanionFollower Companion { get; private set; }
        public MissionPlan Plan { get; private set; }
        public GeneratedWorld World { get; private set; }

        LaunchRequest _current;
        Checkpoint _checkpoint;
        CameraDirector _director;
        MissionRuntime _mission;
        HUD _hud;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            _hud = GetComponent<HUD>();
            if (_hud == null) _hud = gameObject.AddComponent<HUD>();
            _director = EnsureCamera(DomainLibrary.Convergence);
            GameSettings.Load();

            if (skipTitleScreen || replayLastRun) Setup(BuildInspectorRequest());
            else ShowTitle();
        }

        LaunchRequest BuildInspectorRequest()
        {
            if (replayLastRun)
            {
                var last = SeedReplay.LoadLatest();
                if (last != null)
                {
                    Debug.Log($"[World Between Answers] Replaying the last run (seed {last.seed}).");
                    return LaunchRequest.FromRecord(last);
                }
                Debug.LogWarning("[World Between Answers] No run record found to replay; starting a new run.");
            }

            return new LaunchRequest
            {
                Seed = seed != 0 ? seed : NewSeed(),
                Protagonist = forceProtagonist ? protagonist : (CharacterId?)null,
                Domain = forceDomain ? domain : (DomainId?)null,
                Story = resetStoryOnStart ? StoryState.NewGame().ToData() : null
            };
        }

        static int NewSeed() => UnityEngine.Random.Range(1, 1000000);

        // ------------------------------------------------------------------ Public flow

        public void ShowTitle()
        {
            Teardown();
            _current = null;
            ApplyAtmosphere(DomainLibrary.Convergence);
            var camera = Camera.main;
            if (camera != null) camera.transform.SetPositionAndRotation(new Vector3(0f, 4f, -10f), Quaternion.Euler(8f, 0f, 0f));
            _hud.ShowTitle(StoryState.LoadOrNew());
        }

        public void ReturnToTitle() => ShowTitle();

        public void BeginExpedition(int? requestedSeed, CharacterId? requestedProtagonist, DomainId? requestedDomain) =>
            Setup(new LaunchRequest { Seed = requestedSeed ?? NewSeed(), Protagonist = requestedProtagonist, Domain = requestedDomain, Story = null });

        public void ReplayLastRun()
        {
            var last = SeedReplay.LoadLatest();
            if (last == null)
            {
                HUD.Toast("There is no run to replay yet.");
                ShowTitle();
                return;
            }
            Setup(LaunchRequest.FromRecord(last));
        }

        public void Restart(bool sameSeed)
        {
            if (_current == null) return;
            var story = _mission != null ? _mission.Story.ToData() : _current.Story;
            Setup(sameSeed
                ? new LaunchRequest { Seed = _current.Seed, Protagonist = _current.Protagonist, Domain = _current.Domain, Story = _current.Story }
                : new LaunchRequest { Seed = NewSeed(), Protagonist = _current.Protagonist, Domain = _current.Domain, Story = story });
        }

        public void ResetStoryAndRestart()
        {
            StoryState.DeleteSave();
            Setup(new LaunchRequest
            {
                Seed = NewSeed(),
                Protagonist = _current?.Protagonist,
                Domain = _current?.Domain,
                Story = StoryState.NewGame().ToData()
            });
            HUD.Toast("Story progress reset to Act I.");
        }

        public void Respawn(string message)
        {
            if (Player == null || World == null) return;
            var point = _checkpoint != null ? _checkpoint.SafePoint : World.Spawn;
            Player.Teleport(point + Vector3.up * 0.2f);
            HUD.Toast(message);
            if (_mission != null)
            {
                _mission.Log("respawn");
                _mission.Bark(BarkEvent.Fall, repeatable: true);
            }
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ------------------------------------------------------------------ Run lifecycle

        void Setup(LaunchRequest request)
        {
            Teardown();

            var story = request.Story != null ? StoryState.FromData(request.Story) : StoryState.LoadOrNew();
            var startingStory = story.ToData();

            MissionPlan plan;
            GeneratedWorld world;
            try
            {
                plan = NarrativeCompiler.Compile(request.Seed, story, request.Protagonist, request.Domain);
                world = WorldGenerator.Generate(plan, story, PlayerCapabilities.For(plan.Protagonist));
            }
            catch (InvalidOperationException e)
            {
                Debug.LogError("[World Between Answers] " + e.Message);
                ShowTitle();
                HUD.Toast("No valid expedition exists for that choice. Try another protagonist or domain.");
                return;
            }

            Plan = plan;
            World = world;
            _current = new LaunchRequest { Seed = request.Seed, Protagonist = request.Protagonist, Domain = request.Domain, Story = startingStory };

            var record = new RunRecord
            {
                seed = request.Seed,
                forcedProtagonist = request.Protagonist?.ToString() ?? "",
                forcedDomain = request.Domain?.ToString() ?? "",
                startingStory = startingStory,
                protagonist = plan.Protagonist.Id.ToString(),
                domain = plan.Domain.Id.ToString(),
                missionTemplate = plan.Template.Id,
                revelation = plan.Revelation.Id,
                startedUtc = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"),
                compilerReport = new List<string>(plan.Report),
                generatorLog = new List<string>(world.Log)
            };

            ApplyAtmosphere(plan.Domain);
            Player = SpawnPlayer(plan.Protagonist, world.Spawn, world.Palette);
            Companion = CompanionFollower.Spawn(plan.Companion, Player, world.Palette);
            _director = EnsureCamera(plan.Domain);
            _director.Init(Player);

            _mission = gameObject.AddComponent<MissionRuntime>();
            _mission.Init(plan, story, record, world, Companion);
            _hud.Init(_mission);
            _hud.ShowBriefing();

            _checkpoint = null;
            SeedReplay.Save(record);
            Debug.Log($"[World Between Answers] Seed {plan.Seed}: {plan.Template.Title} in {plan.Domain.Name} as {plan.Protagonist.Name}, with {plan.Companion.Name}.\n" +
                      string.Join("\n", plan.Report) + "\n" + string.Join("\n", world.Log));
        }

        void Teardown()
        {
            if (World != null && World.Root != null)
            {
                World.Root.SetActive(false);
                Destroy(World.Root);
            }
            if (Player != null)
            {
                Player.gameObject.SetActive(false);
                Destroy(Player.gameObject);
            }
            if (Companion != null) Destroy(Companion.gameObject);
            if (_mission != null) Destroy(_mission);
            World = null;
            Plan = null;
            Player = null;
            Companion = null;
            Interactor = null;
            Abilities = null;
            _mission = null;
        }

        void Update()
        {
            if (Player == null || World == null) return;

            var feet = Player.transform.position;
            foreach (var checkpoint in Checkpoint.All)
            {
                if (checkpoint == _checkpoint || !checkpoint.Area.Contains(feet + Vector3.up * 0.5f)) continue;
                _checkpoint = checkpoint;
                if (_director != null) _director.CurrentModule = checkpoint.Module;
                break;
            }

            if (feet.y < World.MinY - 12f) Respawn("The path does not remember you falling. Try again.");

            if (HUD.IsChoiceOpen || HUD.IsInMenu) return;
            if (Input.GetKeyDown(KeyCode.R)) Restart(sameSeed: true);
            else if (Input.GetKeyDown(KeyCode.N)) Restart(sameSeed: false);
            else if (Input.GetKeyDown(KeyCode.F9)) ResetStoryAndRestart();
        }

        // ------------------------------------------------------------------ Scene setup

        PlayerController SpawnPlayer(CharacterDefinition character, Vector3 at, MaterialPalette palette)
        {
            const int ignoreRaycastLayer = 2; // keeps the player out of camera, ground and interaction casts
            var go = new GameObject(character.Name) { layer = ignoreRaycastLayer };
            go.transform.position = at + Vector3.up * 0.2f;
            var controller = go.AddComponent<PlayerController>();

            var visual = new GameObject("Visual") { layer = ignoreRaycastLayer };
            visual.transform.SetParent(go.transform, false);
            var body = palette.Make(character.Color, 0.2f);
            var trim = palette.Make(character.TrimColor, 0.5f);
            AddPart(visual.transform, PrimitiveType.Capsule, "Body", new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.9f, 0.7f), body);
            AddPart(visual.transform, PrimitiveType.Cube, "Visor", new Vector3(0f, 1.5f, 0.28f), new Vector3(0.45f, 0.12f, 0.12f), trim);
            switch (character.Id)
            {
                case CharacterId.Veyra:
                    AddPart(visual.transform, PrimitiveType.Cube, "Satchel of Records", new Vector3(0.38f, 0.95f, -0.05f), new Vector3(0.15f, 0.4f, 0.45f), trim);
                    break;
                case CharacterId.Orren:
                    AddPart(visual.transform, PrimitiveType.Cylinder, "Oathwright's Mantle", new Vector3(0f, 1.42f, 0f), new Vector3(1f, 0.06f, 1f), trim);
                    break;
                case CharacterId.Kest:
                    AddPart(visual.transform, PrimitiveType.Cube, "Borrowed Mask", new Vector3(0f, 1.55f, 0.36f), new Vector3(0.36f, 0.3f, 0.05f), trim);
                    break;
                case CharacterId.Nhal:
                    AddPart(visual.transform, PrimitiveType.Sphere, "Wind-Bell", new Vector3(0.36f, 1.1f, 0.1f), new Vector3(0.22f, 0.22f, 0.22f), trim);
                    break;
                case CharacterId.Iven:
                    AddPart(visual.transform, PrimitiveType.Cube, "Lens of Futures", new Vector3(0f, 1.55f, 0.36f), new Vector3(0.5f, 0.06f, 0.05f), trim);
                    break;
            }
            controller.SetVisualRoot(visual.transform);

            Abilities = go.AddComponent<PlayerAbilities>();
            Abilities.Init(character);
            Interactor = go.AddComponent<PlayerInteractor>();
            return controller;
        }

        static void AddPart(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 scale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.layer = parent.gameObject.layer;
            Geo.RemoveCollider(part);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
        }

        static void ApplyAtmosphere(DomainDefinition d)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = d.Fog;
            RenderSettings.fogDensity = d.FogDensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = d.Ambient;

            Light sun = null;
            foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (light.type == LightType.Directional) { sun = light; break; }
            if (sun == null)
            {
                sun = new GameObject("Directional Light").AddComponent<Light>();
                sun.type = LightType.Directional;
            }
            sun.color = d.LightColor;
            sun.intensity = d.LightIntensity;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(d.LightEuler);

            var camera = Camera.main;
            if (camera != null) camera.backgroundColor = d.Fog;
            if (AmbientScore.Instance != null) AmbientScore.Instance.Configure(d.MusicRootHz);
        }

        static CameraDirector EnsureCamera(DomainDefinition d)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                camera = go.AddComponent<Camera>();
            }
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = d.Fog;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 400f;
            camera.fieldOfView = 65f;

            if (camera.GetComponent<AudioListener>() == null) camera.gameObject.AddComponent<AudioListener>();
            var score = camera.GetComponent<AmbientScore>();
            if (score == null) score = camera.gameObject.AddComponent<AmbientScore>();
            score.Configure(d.MusicRootHz);
            GameSettings.Apply();

            var director = camera.GetComponent<CameraDirector>();
            if (director == null) director = camera.gameObject.AddComponent<CameraDirector>();
            return director;
        }
    }
}
