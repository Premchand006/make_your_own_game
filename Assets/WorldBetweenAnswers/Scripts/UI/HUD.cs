using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// The game's interface, drawn with IMGUI so it needs no UI packages or prefabs: title screen,
    /// briefing, status, prompts, evidence cards, dialogue, the choice, epilogue, ending and credits,
    /// pause and settings, and the compiler/validator report (F1). Button presses are deferred to
    /// Update so that IMGUI layout stays stable.
    /// </summary>
    public sealed class HUD : MonoBehaviour
    {
        enum Panel { None, Title, Briefing, Dialogue, Choice, Epilogue, Ending, Pause, Settings, ConfirmReset }

        sealed class Message
        {
            public string Title;
            public string Body;
            public float Seconds;
            public float Until;
        }

        public static HUD Instance { get; private set; }
        public static bool IsModal => Instance != null && Instance._panel != Panel.None;
        public static bool IsChoiceOpen => Instance != null && (Instance._panel == Panel.Choice || Instance._panel == Panel.Dialogue);
        public static bool IsInMenu => Instance != null && (Instance._panel == Panel.Title || Instance._panel == Panel.Pause || Instance._panel == Panel.Settings || Instance._panel == Panel.ConfirmReset);
        public static bool InputConsumedThisFrame => Instance != null && Instance._closedOnFrame == Time.frameCount;

        const float VirtualHeight = 900f;

        Panel _panel = Panel.None;
        Panel _settingsReturn = Panel.Pause;
        Action _pending;
        int _closedOnFrame = -1;
        MissionRuntime _mission;

        readonly List<Message> _toasts = new List<Message>();
        readonly Queue<Message> _narratives = new Queue<Message>();
        Message _narrative;
        bool _showReport, _showHelp;
        Vector2 _reportScroll, _panelScroll;

        List<DialogueLine> _dialogue;
        int _dialogueIndex;
        Action _dialogueDone;

        // Title screen selections.
        StoryState _titleStory;
        int _titleProtagonist = -1;
        int _titleDomain = -1;
        string _titleSeed = "";
        bool _canReplay;

        GUIStyle _box, _title, _heading, _body, _small, _button, _prompt, _speaker;
        Texture2D _panelTexture, _shadeTexture;
        Color _accent = new Color(0.95f, 0.85f, 0.6f);
        bool _stylesDirty = true;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_panelTexture != null) Destroy(_panelTexture);
            if (_shadeTexture != null) Destroy(_shadeTexture);
        }

        public void Init(MissionRuntime mission)
        {
            _mission = mission;
            _accent = Color.Lerp(mission.Plan.Domain.Accent, Color.white, 0.25f);
            _stylesDirty = true;
            _toasts.Clear();
            _narratives.Clear();
            _narrative = null;
            _panel = Panel.None;
            _pending = null;
        }

        // ------------------------------------------------------------------ API

        public static void Toast(string text)
        {
            if (Instance == null)
            {
                Debug.Log(text);
                return;
            }
            Instance._toasts.Add(new Message { Body = text, Until = Time.time + 5f });
            while (Instance._toasts.Count > 5) Instance._toasts.RemoveAt(0);
        }

        public static void Narrative(string title, string body, float seconds = 8f)
        {
            if (Instance == null)
            {
                Debug.Log($"{title}: {body}");
                return;
            }
            Instance._narratives.Enqueue(new Message { Title = title, Body = body, Seconds = seconds });
        }

        public void ShowTitle(StoryState story)
        {
            _mission = null;
            _titleStory = story;
            _canReplay = SeedReplay.LoadLatest() != null;
            _accent = new Color(0.95f, 0.85f, 0.6f);
            _stylesDirty = true;
            _toasts.Clear();
            _narratives.Clear();
            _narrative = null;
            _panelScroll = Vector2.zero;
            if (_titleProtagonist >= 0 && !CharacterLibrary.IsUnlocked(CharacterLibrary.All[_titleProtagonist], story)) _titleProtagonist = -1;
            _panel = Panel.Title;
        }

        public void ShowBriefing() => Open(Panel.Briefing);
        public void ShowChoice() => Open(Panel.Choice);
        public void ShowEpilogue() => Open(Panel.Epilogue);
        public void ShowEnding() => Open(Panel.Ending);

        public void ShowDialogue(List<DialogueLine> lines, Action onDone)
        {
            _dialogue = lines;
            _dialogueIndex = 0;
            _dialogueDone = onDone;
            Open(Panel.Dialogue);
        }

        void Open(Panel panel)
        {
            _panel = panel;
            _panelScroll = Vector2.zero;
        }

        void Close()
        {
            bool wasBriefing = _panel == Panel.Briefing;
            _panel = Panel.None;
            _closedOnFrame = Time.frameCount;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (wasBriefing && _mission != null) _mission.Bark(BarkEvent.Arrival);
        }

        void AdvanceDialogue()
        {
            _dialogueIndex++;
            if (_dialogue != null && _dialogueIndex < _dialogue.Count) return;
            var done = _dialogueDone;
            _dialogueDone = null;
            Close();
            done?.Invoke();
        }

        // ------------------------------------------------------------------ Update

        void Update()
        {
            if (_narrative != null && Time.time > _narrative.Until) _narrative = null;
            if (_narrative == null && _narratives.Count > 0)
            {
                _narrative = _narratives.Dequeue();
                _narrative.Until = Time.time + _narrative.Seconds;
            }
            _toasts.RemoveAll(t => Time.time > t.Until);

            if (_mission != null && !IsInMenu)
            {
                if (Input.GetKeyDown(KeyCode.F1)) _showReport = !_showReport;
                if (Input.GetKeyDown(KeyCode.H)) _showHelp = !_showHelp;
            }
            HandleKeys();

            var action = _pending;
            _pending = null;
            action?.Invoke();

            if (_panel != Panel.None)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else if (Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        void HandleKeys()
        {
            bool confirm = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            switch (_panel)
            {
                case Panel.None:
                    if (Input.GetKeyDown(KeyCode.Escape) && _mission != null) Open(Panel.Pause);
                    break;
                case Panel.Title:
                    if (confirm) _pending = BeginFromTitle;
                    break;
                case Panel.Briefing:
                    if (confirm || Input.GetKeyDown(KeyCode.E)) _pending = Close;
                    break;
                case Panel.Dialogue:
                    if (confirm || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)) _pending = AdvanceDialogue;
                    break;
                case Panel.Choice:
                    for (int i = 0; i < _mission.Plan.Consequences.Length && i < 9; i++)
                        if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                        {
                            int index = i;
                            _pending = () => _mission.Choose(index);
                        }
                    break;
                case Panel.Epilogue:
                case Panel.Ending:
                    if (confirm) _pending = Close;
                    break;
                case Panel.Pause:
                    if (Input.GetKeyDown(KeyCode.Escape)) _pending = Close;
                    break;
                case Panel.Settings:
                    if (Input.GetKeyDown(KeyCode.Escape)) _pending = LeaveSettings;
                    break;
                case Panel.ConfirmReset:
                    if (Input.GetKeyDown(KeyCode.Escape)) _pending = () => Open(Panel.Title);
                    break;
            }
        }

        void BeginFromTitle()
        {
            int? seed = int.TryParse(_titleSeed.Trim(), out int parsed) && parsed != 0 ? parsed : (int?)null;
            CharacterId? protagonist = _titleProtagonist >= 0 ? (CharacterId)_titleProtagonist : (CharacterId?)null;
            DomainId? domain = _titleDomain >= 0 ? (DomainId)_titleDomain : (DomainId?)null;
            _panel = Panel.None;
            GameBootstrap.Instance.BeginExpedition(seed, protagonist, domain);
        }

        void LeaveSettings()
        {
            GameSettings.Save();
            Open(_settingsReturn);
        }

        // ------------------------------------------------------------------ Drawing

        void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            float w = Screen.width / scale;
            float h = Screen.height / scale;

            if (_panel == Panel.Title || _panel == Panel.ConfirmReset || (_panel == Panel.Settings && _settingsReturn == Panel.Title))
            {
                GUI.DrawTexture(new Rect(0f, 0f, w, h), _shadeTexture);
                if (_panel == Panel.Title) DrawTitle(w, h);
                else if (_panel == Panel.ConfirmReset) DrawConfirmReset(w, h);
                else DrawSettings(w, h);
                DrawToasts(w, h);
                return;
            }

            if (_mission == null || _mission.Plan == null) return;

            DrawStatus();
            DrawPrompts(w, h);
            DrawToasts(w, h);
            DrawNarrative(w);
            if (_showReport) DrawReport(w, h);
            if (_showHelp) DrawHelp(h);

            switch (_panel)
            {
                case Panel.Briefing: DrawBriefing(w, h); break;
                case Panel.Dialogue: DrawDialogue(w, h); break;
                case Panel.Choice: DrawChoice(w, h); break;
                case Panel.Epilogue: DrawEpilogue(w, h); break;
                case Panel.Ending: DrawEnding(w, h); break;
                case Panel.Pause: DrawPause(w, h); break;
                case Panel.Settings: DrawSettings(w, h); break;
            }
        }

        void DrawTitle(float w, float h)
        {
            var story = _titleStory ?? StoryState.NewGame();
            BeginModal(w, h, 760f, shade: false);
            GUILayout.Label("THE WORLD BETWEEN ANSWERS", _title);
            GUILayout.Label("Every truth has a shadow. Every choice creates a world that the other choices cannot enter.", _small);
            GUILayout.Space(10f);

            GUILayout.Label(StoryState.ActName(story.Act), _heading);
            GUILayout.Label(story.NextStep, _body);
            string changed = story.DomainsResolved.Count == 0 ? "none yet" : string.Join(", ", story.DomainsResolved.Select(d => DomainLibrary.Get(d).Name));
            GUILayout.Label($"Domains changed: {changed}.   Expeditions completed: {story.ExpeditionsCompleted}.", _small);
            if (story.GameComplete)
            {
                var ending = StoryCanon.WorldThatCanDisagree.Consequences.FirstOrDefault(c => c.Id == story.Ending);
                if (ending != null) GUILayout.Label($"Ending reached: {ending.Label}.", _small);
            }
            GUILayout.Space(10f);

            // Protagonist selector: "the story chooses", or any unlocked character.
            GUILayout.BeginHorizontal();
            GUILayout.Label("Protagonist", _heading, GUILayout.Width(150f));
            if (GUILayout.Button("<", _button, GUILayout.Width(44f))) _pending = () => _titleProtagonist = CycleProtagonist(story, -1);
            string protagonistLabel = _titleProtagonist < 0 ? "Chosen by the story" : $"{CharacterLibrary.All[_titleProtagonist].Name}, {CharacterLibrary.All[_titleProtagonist].Title}";
            GUILayout.Label(protagonistLabel, _body, GUILayout.Width(420f));
            if (GUILayout.Button(">", _button, GUILayout.Width(44f))) _pending = () => _titleProtagonist = CycleProtagonist(story, 1);
            GUILayout.EndHorizontal();
            foreach (var locked in CharacterLibrary.All.Where(c => !CharacterLibrary.IsUnlocked(c, story)))
                GUILayout.Label($"{locked.Name}, {locked.Title}: {locked.UnlockHint}", _small);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Domain", _heading, GUILayout.Width(150f));
            if (GUILayout.Button("<", _button, GUILayout.Width(44f))) _pending = () => _titleDomain = CycleDomain(-1);
            GUILayout.Label(_titleDomain < 0 ? "Chosen by the story" : DomainLibrary.All[_titleDomain].Name, _body, GUILayout.Width(420f));
            if (GUILayout.Button(">", _button, GUILayout.Width(44f))) _pending = () => _titleDomain = CycleDomain(1);
            GUILayout.EndHorizontal();
            if (story.Act == 4 || story.Act == 5)
                GUILayout.Label("The main story's next beat is ready: it takes place in the Convergence whatever domain you pick.", _small);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Seed", _heading, GUILayout.Width(150f));
            _titleSeed = new string(GUILayout.TextField(_titleSeed, 9, GUILayout.Width(200f)).Where(char.IsDigit).ToArray());
            GUILayout.Label(_titleSeed.Length == 0 ? "random" : "the same seed always builds the same expedition", _small);
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            if (GUILayout.Button("Begin expedition   [Enter]", _button)) _pending = BeginFromTitle;
            GUILayout.BeginHorizontal();
            if (_canReplay && GUILayout.Button("Replay last run", _button)) _pending = () => { _panel = Panel.None; GameBootstrap.Instance.ReplayLastRun(); };
            if (GUILayout.Button("Settings", _button)) _pending = () => { _settingsReturn = Panel.Title; Open(Panel.Settings); };
            if (GUILayout.Button("Reset story", _button)) _pending = () => Open(Panel.ConfirmReset);
            if (GUILayout.Button("Quit", _button)) _pending = GameBootstrap.Quit;
            GUILayout.EndHorizontal();
            EndModal();
        }

        int CycleProtagonist(StoryState story, int step)
        {
            int count = CharacterLibrary.All.Length;
            int index = _titleProtagonist;
            for (int i = 0; i <= count; i++)
            {
                index += step;
                if (index >= count) index = -1;
                if (index < -1) index = count - 1;
                if (index < 0 || CharacterLibrary.IsUnlocked(CharacterLibrary.All[index], story)) return index;
            }
            return -1;
        }

        int CycleDomain(int step)
        {
            int regular = DomainLibrary.All.Count(d => d.IsRegular);
            int index = _titleDomain + step;
            if (index >= regular) index = -1;
            if (index < -1) index = regular - 1;
            return index;
        }

        void DrawConfirmReset(float w, float h)
        {
            BeginModal(w, h, 560f, shade: false);
            GUILayout.Label("Reset story progress?", _title);
            GUILayout.Label("Every revealed truth, changed domain, relationship and ending will be forgotten. The story will begin again at Act I.", _body);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Forget everything", _button)) _pending = () =>
            {
                StoryState.DeleteSave();
                ShowTitle(StoryState.NewGame());
                Toast("Story progress reset to Act I.");
            };
            if (GUILayout.Button("Keep my story", _button)) _pending = () => Open(Panel.Title);
            GUILayout.EndHorizontal();
            EndModal();
        }

        void DrawStatus()
        {
            var plan = _mission.Plan;
            var director = CameraDirector.Instance;
            var game = GameBootstrap.Instance;
            GUILayout.BeginArea(new Rect(16f, 16f, 480f, 420f));
            GUILayout.BeginVertical(_box);
            GUILayout.Label($"THE WORLD BETWEEN ANSWERS   ·   {StoryState.ActName(_mission.Story.Act)}", _small);
            GUILayout.Label(plan.Template.Title, _heading);
            GUILayout.Label($"{plan.Protagonist.Name}, {plan.Protagonist.Title}   ·   {plan.Domain.Name}", _body);
            GUILayout.Label("Objective: " + _mission.Objective, _body);
            string camera = director != null ? director.Mode.Label() : "";
            int trust = _mission.Story.Trust(plan.Protagonist.Id, plan.Companion.Id);
            GUILayout.Label($"Seed {plan.Seed}   ·   Camera: {camera}   ·   Companion: {plan.Companion.Name} (trust {trust:+0;-0;0})", _small);
            if (!string.IsNullOrEmpty(BindableBridge.ActiveVowStatus)) GUILayout.Label(BindableBridge.ActiveVowStatus, _heading);
            if (game != null && game.Player != null && game.Player.PatternStatus != null) GUILayout.Label(game.Player.PatternStatus, _heading);
            if (!string.IsNullOrEmpty(TideWater.Status)) GUILayout.Label(TideWater.Status, _heading);
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void DrawPrompts(float w, float h)
        {
            var game = GameBootstrap.Instance;
            if (game == null) return;
            if (_panel == Panel.None && game.Interactor != null && game.Interactor.Current != null)
                GUI.Label(new Rect(0f, h - 120f, w, 32f), "[E]  " + game.Interactor.Current.Prompt, _prompt);
            if (game.Abilities != null)
                GUI.Label(new Rect(16f, h - 40f, 1000f, 28f), game.Abilities.StatusLine + "     [Space] jump   [C] camera   [H] help   [F1] compiler report   [Esc] pause", _small);
        }

        void DrawToasts(float w, float h)
        {
            if (_toasts.Count == 0) return;
            GUILayout.BeginArea(new Rect(w - 476f, h - 420f, 460f, 370f));
            GUILayout.FlexibleSpace();
            foreach (var toast in _toasts) GUILayout.Label(toast.Body, _box);
            GUILayout.EndArea();
        }

        void DrawNarrative(float w)
        {
            if (_narrative == null || _panel != Panel.None) return;
            GUILayout.BeginArea(new Rect((w - 660f) * 0.5f, 60f, 660f, 380f));
            GUILayout.BeginVertical(_box);
            GUILayout.Label(_narrative.Title, _heading);
            GUILayout.Label(_narrative.Body, _body);
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void DrawBriefing(float w, float h)
        {
            var plan = _mission.Plan;
            var p = plan.Protagonist;
            BeginModal(w, h, 800f);
            _panelScroll = GUILayout.BeginScrollView(_panelScroll, GUILayout.MaxHeight(h - 140f));
            GUILayout.Label(StoryState.ActName(_mission.Story.Act).ToUpperInvariant(), _small);
            GUILayout.Label(plan.Template.Title, _title);
            GUILayout.Label(plan.Template.Summary, _body);
            GUILayout.Space(8f);
            GUILayout.Label("World law: " + plan.Domain.Name, _heading);
            GUILayout.Label(plan.WorldLaw, _body);
            GUILayout.Label("Protagonist: " + p.Name + ", " + p.Title, _heading);
            GUILayout.Label($"Belief: {p.Belief}\nWeakness: {p.Weakness}\n{p.AbilityName}: {p.AbilityHint}", _body);
            GUILayout.Label("Want", _heading);
            GUILayout.Label($"{p.Name} wants to {plan.Want}.", _body);
            GUILayout.Label("Conflict: " + plan.Conflict.Principle.Label(), _heading);
            GUILayout.Label($"•  {plan.Conflict.PositionA}\n•  {plan.Conflict.PositionB}", _body);
            GUILayout.Label("Companion: " + plan.Companion.Name + ", " + plan.Companion.Title, _heading);
            GUILayout.Label($"Belief: {plan.Companion.Belief}", _body);
            GUILayout.Label($"Verb: {plan.Verb}.   The revelation stays sealed until you make the choice.   Seed {plan.Seed}.", _small);
            GUILayout.EndScrollView();
            GUILayout.Space(6f);
            if (GUILayout.Button("Begin   [Enter]", _button)) _pending = Close;
            EndModal();
        }

        void DrawDialogue(float w, float h)
        {
            if (_dialogue == null || _dialogueIndex >= _dialogue.Count) return;
            var line = _dialogue[_dialogueIndex];
            GUILayout.BeginArea(new Rect((w - 820f) * 0.5f, h - 300f, 820f, 260f));
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(_box);
            GUILayout.Label(line.Speaker, _speaker);
            GUILayout.Label(line.Text, _body);
            GUILayout.Space(6f);
            if (GUILayout.Button($"Continue   [E]   ({_dialogueIndex + 1}/{_dialogue.Count})", _button)) _pending = AdvanceDialogue;
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void DrawChoice(float w, float h)
        {
            var plan = _mission.Plan;
            bool sight = plan.Protagonist.Ability == AbilityKind.ProbabilitySight;
            BeginModal(w, h, 800f);
            _panelScroll = GUILayout.BeginScrollView(_panelScroll, GUILayout.MaxHeight(h - 100f));
            GUILayout.Label(plan.Template.ChoicePrompt, _title);
            GUILayout.Label($"{plan.Conflict.Principle.Label()}\n•  {plan.Conflict.PositionA}\n•  {plan.Conflict.PositionB}", _body);
            GUILayout.Space(8f);
            for (int i = 0; i < plan.Consequences.Length; i++)
            {
                var option = plan.Consequences[i];
                string projection = sight && !string.IsNullOrEmpty(option.Projection) ? $"\n<size=12><i>Probability Sight: {option.Projection}</i></size>" : "";
                if (_mission.IsForbiddenByIven(option))
                {
                    GUILayout.Label($"{i + 1}.  {option.Label}  (forbidden)\n<size=13>Iven: \"{CharacterVoices.IvenOverride}\"</size>", _box);
                    if (GUILayout.Button("Overrule Iven: it is not his choice   (trust with Iven -1)", _button)) _pending = _mission.ChallengeIven;
                    continue;
                }
                int index = i;
                if (GUILayout.Button($"{i + 1}.  {option.Label}\n<size=13>{option.Description}</size>{projection}", _button)) _pending = () => _mission.Choose(index);
            }
            GUILayout.Space(6f);
            GUILayout.Label("The Measure would choose for you. Here, no one will.", _small);
            GUILayout.EndScrollView();
            EndModal();
        }

        void DrawEpilogue(float w, float h)
        {
            var plan = _mission.Plan;
            var chosen = _mission.Chosen;
            BeginModal(w, h, 800f);
            _panelScroll = GUILayout.BeginScrollView(_panelScroll, GUILayout.MaxHeight(h - 100f));
            GUILayout.Label(StoryState.ActName(_mission.Story.Act).ToUpperInvariant(), _small);
            if (chosen != null)
            {
                GUILayout.Label(chosen.Label, _title);
                GUILayout.Label($"{plan.Protagonist.Name}: \"{chosen.ReactionOf(plan.Protagonist.Id)}\"", _body);
                GUILayout.Label($"{plan.Companion.Name}: \"{chosen.ReactionOf(plan.Companion.Id)}\"", _body);
            }
            GUILayout.Space(8f);
            if (_mission.RevelationDelivered)
            {
                GUILayout.Label((plan.Revelation.IsMajor ? "Story revelation: " : "Revelation: ") + plan.Revelation.Title, _heading);
                GUILayout.Label(plan.Revelation.Text, _body);
            }
            GUILayout.Space(6f);
            GUILayout.Label($"Next: {_mission.Story.NextStep}", _body);
            GUILayout.Label($"Trust between {plan.Protagonist.Name} and {plan.Companion.Name}: {_mission.Story.Trust(plan.Protagonist.Id, plan.Companion.Id):+0;-0;0}.   Expeditions completed: {_mission.Story.ExpeditionsCompleted}.   Story progress is saved.", _small);
            GUILayout.EndScrollView();
            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Replay this seed   [R]", _button)) _pending = () => GameBootstrap.Instance.Restart(sameSeed: true);
            if (GUILayout.Button("New expedition   [N]", _button)) _pending = () => GameBootstrap.Instance.Restart(sameSeed: false);
            if (GUILayout.Button("Keep exploring   [Enter]", _button)) _pending = Close;
            GUILayout.EndHorizontal();
            EndModal();
        }

        void DrawEnding(float w, float h)
        {
            var plan = _mission.Plan;
            var chosen = _mission.Chosen;
            var story = _mission.Story;
            BeginModal(w, h, 860f);
            _panelScroll = GUILayout.BeginScrollView(_panelScroll, GUILayout.MaxHeight(h - 110f));
            GUILayout.Label("A WORLD THAT CAN DISAGREE", _title);
            if (chosen != null)
            {
                GUILayout.Label(chosen.Label, _heading);
                GUILayout.Label(chosen.EndingText, _body);
                GUILayout.Label($"{plan.Protagonist.Name}: \"{chosen.ReactionOf(plan.Protagonist.Id)}\"", _body);
                GUILayout.Label($"{plan.Companion.Name}: \"{chosen.ReactionOf(plan.Companion.Id)}\"", _body);
            }
            GUILayout.Space(8f);
            GUILayout.Label(plan.Revelation.Text, _body);
            GUILayout.Space(8f);
            GUILayout.Label("Afterwards", _heading);
            foreach (var character in CharacterLibrary.All)
            {
                bool close = character.Id == plan.Protagonist.Id
                    ? CharacterLibrary.All.Where(o => o.Id != character.Id).Sum(o => story.Trust(character.Id, o.Id)) >= 0
                    : story.Trust(plan.Protagonist.Id, character.Id) >= 1;
                GUILayout.Label(CharacterVoices.Epilogue(character.Id, close), _body);
            }
            GUILayout.Space(6f);
            GUILayout.Label(CharacterVoices.LeaningSummary(story), _body);
            GUILayout.Label($"Domains changed: {string.Join(", ", story.DomainsResolved.Select(d => DomainLibrary.Get(d).Name))}.   Expeditions: {story.ExpeditionsCompleted}.", _small);
            GUILayout.Space(10f);
            GUILayout.Label("THE WORLD BETWEEN ANSWERS", _heading);
            GUILayout.Label("A prototype built from the narrative and world-design bible in game.docx.\nEvery world, character and line is original to this project. Built in Unity with greybox geometry and synthesised sound.\nThank you for playing.", _small);
            GUILayout.EndScrollView();
            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Keep exploring   [Enter]", _button)) _pending = Close;
            if (GUILayout.Button("Return to title", _button)) _pending = () => GameBootstrap.Instance.ReturnToTitle();
            GUILayout.EndHorizontal();
            EndModal();
        }

        void DrawPause(float w, float h)
        {
            BeginModal(w, h, 460f);
            GUILayout.Label("Paused", _title);
            GUILayout.Label(_mission.Objective, _body);
            GUILayout.Space(8f);
            if (GUILayout.Button("Resume   [Esc]", _button)) _pending = Close;
            if (GUILayout.Button("Settings", _button)) _pending = () => { _settingsReturn = Panel.Pause; Open(Panel.Settings); };
            if (GUILayout.Button(_showHelp ? "Hide controls" : "Show controls", _button)) _pending = () => _showHelp = !_showHelp;
            if (GUILayout.Button("Replay this seed", _button)) _pending = () => GameBootstrap.Instance.Restart(sameSeed: true);
            if (GUILayout.Button("Return to title", _button)) _pending = () => GameBootstrap.Instance.ReturnToTitle();
            if (GUILayout.Button("Quit", _button)) _pending = GameBootstrap.Quit;
            EndModal();
        }

        void DrawSettings(float w, float h)
        {
            BeginModal(w, h, 560f, shade: _settingsReturn != Panel.Title);
            GUILayout.Label("Settings", _title);
            GameSettings.MouseSensitivity = Slider($"Mouse sensitivity: {GameSettings.MouseSensitivity:0.0}", GameSettings.MouseSensitivity, 0.5f, 6f);
            GameSettings.InvertY = GUILayout.Toggle(GameSettings.InvertY, "  Invert vertical look", GUILayout.Height(28f));
            GameSettings.MasterVolume = Slider($"Master volume: {GameSettings.MasterVolume * 100f:0}%", GameSettings.MasterVolume, 0f, 1f);
            GameSettings.MusicVolume = Slider($"Music volume: {GameSettings.MusicVolume * 100f:0}%", GameSettings.MusicVolume, 0f, 1f);
            GameSettings.Apply();
            GUILayout.Space(8f);
            if (GUILayout.Button("Back   [Esc]", _button)) _pending = LeaveSettings;
            EndModal();
        }

        float Slider(string label, float value, float min, float max)
        {
            GUILayout.Label(label, _body);
            return GUILayout.HorizontalSlider(value, min, max, GUILayout.Height(24f));
        }

        void DrawReport(float w, float h)
        {
            GUILayout.BeginArea(new Rect(w - 636f, 16f, 620f, h - 140f));
            GUILayout.BeginVertical(_box);
            _reportScroll = GUILayout.BeginScrollView(_reportScroll);
            GUILayout.Label("Narrative compiler", _heading);
            foreach (var line in _mission.Plan.Report) GUILayout.Label(line, _small);
            GUILayout.Space(8f);
            GUILayout.Label("World generator and level validator", _heading);
            foreach (var line in _mission.World.Log) GUILayout.Label(line, _small);
            GUILayout.Space(8f);
            GUILayout.Label($"Run records: {SeedReplay.Folder}", _small);
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void DrawHelp(float h)
        {
            GUILayout.BeginArea(new Rect(16f, h - 350f, 500f, 300f));
            GUILayout.BeginVertical(_box);
            GUILayout.Label("Controls", _heading);
            GUILayout.Label(
                "WASD / arrows   move              Mouse   look (click to capture)\n" +
                "Space   jump                      E   interact / continue\n" +
                "F   protagonist ability           C   first/third person where allowed\n" +
                "R   replay this seed              N   new expedition\n" +
                "F1   compiler report              F9   reset story progress\n" +
                "Esc   pause                       H   hide this help", _small);
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void BeginModal(float w, float h, float width, bool shade = true)
        {
            if (shade) GUI.DrawTexture(new Rect(0f, 0f, w, h), _shadeTexture);
            GUILayout.BeginArea(new Rect((w - width) * 0.5f, 20f, width, h - 40f));
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(_box);
        }

        void EndModal()
        {
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndArea();
        }

        void EnsureStyles()
        {
            if (!_stylesDirty && _box != null) return;
            _stylesDirty = false;

            if (_panelTexture == null) _panelTexture = SolidTexture(new Color(0.04f, 0.045f, 0.05f, 0.86f));
            if (_shadeTexture == null) _shadeTexture = SolidTexture(new Color(0.02f, 0.02f, 0.025f, 0.72f));

            var text = new Color(0.92f, 0.91f, 0.88f);
            _box = new GUIStyle(GUI.skin.box) { padding = new RectOffset(18, 18, 14, 14), alignment = TextAnchor.UpperLeft, wordWrap = true, fontSize = 15, richText = true };
            _box.normal.background = _panelTexture;
            _box.normal.textColor = text;
            _title = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, wordWrap = true };
            _title.normal.textColor = _accent;
            _heading = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold, wordWrap = true };
            _heading.normal.textColor = _accent;
            _speaker = new GUIStyle(_heading) { fontSize = 19 };
            _body = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true, richText = true };
            _body.normal.textColor = text;
            _small = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true, richText = true };
            _small.normal.textColor = new Color(0.72f, 0.72f, 0.7f);
            _button = new GUIStyle(GUI.skin.button) { fontSize = 16, wordWrap = true, richText = true, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(16, 16, 10, 10) };
            _prompt = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _prompt.normal.textColor = Color.white;
        }

        static Texture2D SolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
