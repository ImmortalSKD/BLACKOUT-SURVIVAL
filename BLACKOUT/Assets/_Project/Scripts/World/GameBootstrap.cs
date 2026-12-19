using UnityEngine;
using UnityEngine.SceneManagement;
using Blackout.Core;
using Blackout.Resources;
using Blackout.Inventory;

namespace Blackout.World
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string _shelterSceneName = "Shelter";
        [SerializeField] private float _defaultDayLength = 1200f;

        private ServiceLocator _serviceLocator;
        private IEventBus _eventBus;
        private IGameStateMachine _stateMachine;
        private ITimeOfDayService _timeOfDayService;
        private IResourceService _resourceService;
        private IInventoryService _inventoryService;

        private void Awake()
        {
            InitializeServices();
            RegisterServices();
            InitializeStateMachine();
            LoadShelterScene();
        }

        private void InitializeServices()
        {
            _serviceLocator = ServiceLocator.Instance;
            _eventBus = new EventBus();
            _stateMachine = new GameStateMachine();
            _timeOfDayService = new TimeOfDayService();
            _resourceService = new ResourceService(_eventBus);
            _inventoryService = new InventoryService(eventBus: _eventBus);
            _timeOfDayService.SetDayLength(_defaultDayLength);

            // Register the ServiceLocator itself first so other services can resolve it
            _serviceLocator.Register(_serviceLocator);
        }

        private void RegisterServices()
        {
            _serviceLocator.Register(_eventBus);
            _serviceLocator.Register(_stateMachine);
            _serviceLocator.Register(_timeOfDayService);
            _serviceLocator.Register(_resourceService);
            _serviceLocator.Register(_inventoryService);
        }

        private void InitializeStateMachine()
        {
            _stateMachine.OnStateChanged += OnStateChanged;
            _stateMachine.TransitionTo(GameState.Boot);
            _stateMachine.TransitionTo(GameState.MainMenu);
        }

        private void LoadShelterScene()
        {
            if (string.IsNullOrEmpty(_shelterSceneName))
                return;

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).name == _shelterSceneName)
                    return; // already loaded — pressing Play with Shelter open must not double-load
            }

            SceneManager.LoadSceneAsync(_shelterSceneName, LoadSceneMode.Additive);
        }

        private void OnStateChanged(GameState previous, GameState current)
        {
            Debug.Log($"[GameBootstrap] State changed: {previous} → {current}");
        }

        private void Update()
        {
            _timeOfDayService.AdvanceTime(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_stateMachine != null)
                _stateMachine.OnStateChanged -= OnStateChanged;

            _serviceLocator?.Clear();
            _eventBus?.Clear();
        }

        public ServiceLocator ServiceLocator => _serviceLocator;
        public IEventBus EventBus => _eventBus;
        public IGameStateMachine StateMachine => _stateMachine;
        public ITimeOfDayService TimeOfDayService => _timeOfDayService;
    }
}