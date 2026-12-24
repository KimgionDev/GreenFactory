using System;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Configuration;
using GreenFactory.Domain;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GreenFactory.Bootstrap
{
    /// <summary>
    /// Root application bootstrapper persisted across scenes.
    /// </summary>
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private const string BootstrapSceneName = "Bootstrap";

        [SerializeField] private GameConfigAsset _gameConfig;
        [SerializeField] private GameplayRulesAsset _gameplayRules;
        [SerializeField] private TrashSpriteCatalogAsset _trashSpriteCatalog;
        [SerializeField] private AnimationBootstrapper _animationBootstrapper;

        private CancellationTokenSource _cts;

        public static GameBootstrapper Instance { get; private set; }

        public IGameConfigProvider ConfigProvider { get; private set; }
        public ITrashSpriteProvider SpriteProvider { get; private set; }
        public ISceneRouter SceneRouter { get; private set; }
        public GameConfigSnapshot CurrentConfig { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            GameLog.ConfigureStackTraceForVerbose();
            InitializeServices();
        }

        private async void Start()
        {
            if (Instance != this)
            {
                return;
            }

            await InitializeConfigAndRouteAsync();
        }

        private void OnDestroy()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void InitializeServices()
        {
            if (_animationBootstrapper == null)
            {
                _animationBootstrapper = GetComponent<AnimationBootstrapper>();
                if (_animationBootstrapper == null)
                {
                    _animationBootstrapper = gameObject.AddComponent<AnimationBootstrapper>();
                }
            }

            _animationBootstrapper.Initialize();

            ConfigProvider = new LocalGameConfigProvider(_gameConfig, _gameplayRules);
            SpriteProvider = new LocalTrashSpriteProvider(_trashSpriteCatalog);
            SceneRouter = new SceneRouter();
        }

        private async Task InitializeConfigAndRouteAsync()
        {
            _cts = new CancellationTokenSource();

            try
            {
                CurrentConfig = await ConfigProvider.LoadAsync(_cts.Token);

                AccountScope initialAccount = AccountScope.CreateGuest();
                GameLog.D(
                    "Boot",
                    "boot_ready",
                    $"cfg={CurrentConfig.ConfigVersion} mode=guest uid={initialAccount.ShortUid}");

                if (SceneManager.GetActiveScene().name == BootstrapSceneName)
                {
                    SceneRouter.GoToMainMenu(new SceneRouteContext(initialAccount));
                }
            }
            catch (OperationCanceledException)
            {
                // Bootstrapper destroyed before config load completed.
            }
            catch (Exception ex)
            {
                GameLog.E("Boot", "boot_failed", ex);
            }
        }
    }
}
