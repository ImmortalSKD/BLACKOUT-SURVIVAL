using UnityEngine;
using UnityEngine.SceneManagement;
using Blackout.Core;
using Blackout.Inventory;
using Blackout.Resources;
using Blackout.SaveLoad;
using Blackout.Survival;
using Blackout.UI;

namespace Blackout.World
{
    [DefaultExecutionOrder(-500)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        private readonly ServiceLocator services = ServiceLocator.Instance;
        private readonly GameStateMachine states = new();
        private readonly EventBus bus = new();
        private SurvivalTuning config;
        private bool inGame, replay;
        private float autosave;
        public Session Run { get; private set; }
        public ISaveLoadService Saves { get; private set; }
        public bool Busy { get; private set; }
        public float Rate { get; set; } = 1;

        private void Awake()
        {
            Application.targetFrameRate = PlayerPrefs.GetInt("fps",60);
            config = UnityEngine.Resources.Load<SurvivalTuning>("District");
            string directory = Application.persistentDataPath;
            if (Application.isBatchMode)
                directory = System.IO.Path.Combine(directory,"BatchTests",System.IO.Path.GetRandomFileName());
            else if (Application.isEditor) directory = System.IO.Path.Combine(directory,"Editor");
            Saves = new SaveLoadService(directory,config);
            Register();
            states.TransitionTo(GameState.Boot);
            SceneManager.sceneLoaded += Loaded;
        }

        private void Register()
        {
            services.Register(this);
            services.Register<IEventBus>(bus);
            services.Register<IGameStateMachine>(states);
            services.Register(Saves);
        }
        private void Loaded(Scene scene, LoadSceneMode mode)
        {
            Busy = false;
            if (scene.name == "Boot")
            {
                bool seen = PlayerPrefs.HasKey(OpeningSettings.SeenKey);
                bool play = OpeningSettings.ShouldPlay(replay,seen,!seen && Saves.Load() != null);
                replay = false;
                if (!seen) OpeningSettings.MarkSeen();
                if (play) Opening.Show(() => Go("MainMenu"));
                else Go("MainMenu");
                return;
            }
            if (scene.name == "Shelter" || scene.name == "Industrial")
            {
                if (Run == null) Prepare(null);
                inGame = true;
                states.TransitionTo(GameState.Shelter);
            }
            if (scene.name == "MainMenu") states.TransitionTo(GameState.MainMenu);
        }
        public void ReplayOpening()
        {
            if (Busy || inGame) return;
            replay = true;
            Go("Boot");
        }
        private void Go(string name)
        {
            Busy = true;
            SceneManager.LoadSceneAsync(name,LoadSceneMode.Single);
        }
        private void Prepare(SavePayload data)
        {
            ClearRun();
            Run = new Session(config,bus,data);
            services.Register(Run);
            services.Register<ITimeOfDayService>(Run.Clock);
            services.Register(Run.Stock);
            services.Register<IInventoryService>(Run.Pack);
            services.Register<ISurvivalNeedsService>(Run.Needs);
            services.Register<IScavengeService>(Run.Search);
            Rate = 1;
            autosave = 0;
        }
        public void Begin(SavePayload data)
        {
            if (Busy) return;
            Prepare(data);
            Go(Run.State.industrial ? "Industrial" : "Shelter");
        }

        public void CrossCanal()
        {
            if (Busy || !inGame || Run.State.chapter != 7) return;
            Run.Clock.IsPaused = false;
            var state = Run.State;
            Run.Advance(Run.Clock.DayLengthSeconds/24f);
            state.industrial = !state.industrial;
            state.x = 0;
            state.z = -2;
            if (!state.industrial) Run.Deposit();
            else Run.Tell("Industrial Zone  /  " + Pumpworks.Goal(state));
            inGame = false;
            Rate = 1;
            Go(state.industrial ? "Industrial" : "Shelter");
        }

        public void Menu()
        {
            if (Busy || !Save()) return;
            ClearRun();
            Go("MainMenu");
        }
        private void ClearRun()
        {
            if (Run == null) return;
            inGame = false;
            Run.Dispose();
            Run = null;
            bus.Clear();
            services.Clear();
            Register();
        }
        public bool Save()
        {
            if (!inGame) return false;
            bool ok = Saves.Save(Run.Snapshot());
            Run.Tell(Saves.Status);
            autosave = 0;
            return ok;
        }
        private void Update()
        {
            if (!inGame || Run.Clock.IsPaused) return;
            Run.Advance(Time.deltaTime * Rate);
            autosave += Time.deltaTime;
            if (autosave > 60) Save();
        }
        private void OnApplicationPause(bool paused) { if (paused && inGame) Save(); }
        private void OnApplicationQuit() { if (inGame) Save(); }
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= Loaded;
            ClearRun();
            services.Clear();
        }
    }
}
