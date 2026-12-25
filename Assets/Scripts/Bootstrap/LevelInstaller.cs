using System;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Components;
using GreenFactory.Configuration;
using GreenFactory.Domain;
using GreenFactory.Presentation;
using UnityEngine;

namespace GreenFactory.Bootstrap
{
    public sealed class LevelInstaller : MonoBehaviour
    {
        [Header("Level Identity")]
        [SerializeField] private string _levelId = "cai_rang";
        [SerializeField] private int _randomSeed = 20261224;

        [Header("Fallback Config Assets (Editor Direct Run)")]
        [SerializeField] private GameConfigAsset _fallbackGameConfig;
        [SerializeField] private GameplayRulesAsset _fallbackGameplayRules;
        [SerializeField] private TrashSpriteCatalogAsset _fallbackTrashSpriteCatalog;

        [Header("Game Feel Assets")]
        [SerializeField] private GameFeelConfigAsset _gameFeelConfig;
        [SerializeField] private CameraShakeConfigAsset _cameraShakeConfig;

        [Header("Scene References")]
        [SerializeField] private ConveyorSceneController _sceneController;
        [SerializeField] private HUDView _hudView;
        [SerializeField] private Camera _worldCamera;

        private CancellationTokenSource _cts;
        private HUDPresenter _hudPresenter;
        private WaveStateMachine _waveStateMachine;

        private async void Start()
        {
            _cts = new CancellationTokenSource();
            try
            {
                await InstallAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                // Destroyed before installation finished.
            }
            catch (Exception ex)
            {
                GameLog.E("Boot", "level_install_failed", ex);
            }
        }

        private void OnDestroy()
        {
            if (_sceneController != null)
            {
                _sceneController.OnWaveTicked -= HandleWaveTicked;
                _sceneController.OnPauseChanged -= HandlePauseChanged;
            }

            _hudPresenter?.Dispose();
            _hudPresenter = null;

            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }

        private async Task InstallAsync(CancellationToken ct)
        {
            IGameConfigProvider configProvider = GameBootstrapper.Instance != null
                ? GameBootstrapper.Instance.ConfigProvider
                : new LocalGameConfigProvider(_fallbackGameConfig, _fallbackGameplayRules);

            ITrashSpriteProvider spriteProvider = GameBootstrapper.Instance != null
                ? GameBootstrapper.Instance.SpriteProvider
                : new LocalTrashSpriteProvider(_fallbackTrashSpriteCatalog);

            GameConfigSnapshot snapshot = await configProvider.LoadAsync(ct);
            if (snapshot == null)
            {
                throw new InvalidOperationException("Loaded GameConfigSnapshot is null.");
            }

            LevelConfigData levelConfig = ResolveLevelConfig(snapshot);
            WaveConfigData waveConfig = ResolveWaveConfig(snapshot, levelConfig.WaveId);
            ScoringConfigData scoringConfig = ResolveScoringConfig(snapshot, levelConfig.LevelId);
            ConveyorFeelSettings feelSettings = BuildFeelSettings(snapshot.GameplayRules);

            var clock = new SimulationClock();
            var randomSource = new SeededRandomSource(_randomSeed);
            var balePool = new BalePool();
            var trashPool = new TrashPool();
            var trashFactory = new TrashFactory(configProvider, spriteProvider, randomSource, trashPool);
            await trashFactory.InitializeAsync(ct);

            _waveStateMachine = new WaveStateMachine(waveConfig, snapshot.GameplayRules);
            var sessionState = new ConveyorSessionState(levelConfig, scoringConfig, snapshot.GameplayRules);

            if (_sceneController != null)
            {
                _sceneController.Initialize(
                    clock,
                    _waveStateMachine,
                    sessionState,
                    trashFactory,
                    balePool,
                    trashPool,
                    waveConfig,
                    feelSettings,
                    _worldCamera != null ? _worldCamera : Camera.main);

                _sceneController.OnWaveTicked += HandleWaveTicked;
                _sceneController.OnPauseChanged += HandlePauseChanged;
            }

            if (_hudView != null)
            {
                _hudPresenter = new HUDPresenter(
                    _hudView,
                    configProvider,
                    sessionState,
                    onSkipRestRequested: () => _sceneController?.SkipRest(),
                    onPauseToggleRequested: () => _sceneController?.TogglePause());

                await _hudPresenter.InitializeAsync(ct);
                _hudPresenter.UpdateWaveState(
                    _waveStateMachine.CurrentPhase,
                    _waveStateMachine.BurstIndex,
                    _waveStateMachine.RemainingRestSeconds,
                    _waveStateMachine.IsRestWarningActive);
            }
        }

        private LevelConfigData ResolveLevelConfig(GameConfigSnapshot snapshot)
        {
            if (snapshot.TryGetLevel(_levelId, out LevelConfigData level))
            {
                return level;
            }

            if (snapshot.Levels.Count > 0)
            {
                return snapshot.Levels[0];
            }

            throw new InvalidOperationException($"Level '{_levelId}' was not found in GameConfigSnapshot.");
        }

        private static WaveConfigData ResolveWaveConfig(GameConfigSnapshot snapshot, string waveId)
        {
            if (snapshot.TryGetWave(waveId, out WaveConfigData wave))
            {
                return wave;
            }

            if (snapshot.Waves.Count > 0)
            {
                return snapshot.Waves[0];
            }

            throw new InvalidOperationException($"Wave '{waveId}' was not found in GameConfigSnapshot.");
        }

        private static ScoringConfigData ResolveScoringConfig(GameConfigSnapshot snapshot, string levelId)
        {
            if (snapshot.TryGetScoring(levelId, out ScoringConfigData scoring))
            {
                return scoring;
            }

            if (snapshot.Scoring.Count > 0)
            {
                return snapshot.Scoring[0];
            }

            throw new InvalidOperationException($"Scoring for level '{levelId}' was not found in GameConfigSnapshot.");
        }

        private ConveyorFeelSettings BuildFeelSettings(GameplayRulesData rules)
        {
            ConveyorFeelSettings defaults = ConveyorFeelSettings.CreateDefault();
            float touchOffsetY = rules != null ? rules.TouchDragOffsetY : defaults.TouchDragOffsetY;

            if (_gameFeelConfig == null)
            {
                return new ConveyorFeelSettings(
                    defaults.BaleHitSquashScaleX,
                    defaults.BaleHitSquashScaleY,
                    defaults.BaleHitDownDurationSeconds,
                    defaults.BaleHitRecoverDurationSeconds,
                    defaults.DragPickupScale,
                    defaults.DragPickupDurationSeconds,
                    defaults.BinBounceScale,
                    defaults.BinBounceDurationSeconds,
                    defaults.BinWrongShakeOffsetPx,
                    defaults.BinWrongShakeDurationSeconds,
                    defaults.ItemReturnDurationSeconds,
                    touchOffsetY,
                    defaults.MouseDragOffsetY,
                    defaults.SfxCoalesceMs);
            }

            return new ConveyorFeelSettings(
                _gameFeelConfig.BaleHitSquashScale.x,
                _gameFeelConfig.BaleHitSquashScale.y,
                _gameFeelConfig.BaleHitDownDurationSeconds,
                _gameFeelConfig.BaleHitRecoverDurationSeconds,
                _gameFeelConfig.DragPickupScale,
                _gameFeelConfig.DragPickupDurationSeconds,
                _gameFeelConfig.BinBounceScale,
                _gameFeelConfig.BinBounceDurationSeconds,
                _gameFeelConfig.BinWrongShakeOffsetPx,
                _gameFeelConfig.BinWrongShakeDurationSeconds,
                _gameFeelConfig.ItemReturnDurationSeconds,
                touchOffsetY,
                defaults.MouseDragOffsetY,
                defaults.SfxCoalesceMs);
        }

        private void HandleWaveTicked(WaveTickResult result)
        {
            if (_hudPresenter == null || _waveStateMachine == null)
            {
                return;
            }

            _hudPresenter.UpdateWaveState(
                result.CurrentPhase,
                result.BurstIndex,
                _waveStateMachine.RemainingRestSeconds,
                _waveStateMachine.IsRestWarningActive);
        }

        private void HandlePauseChanged(bool isPaused)
        {
            _hudPresenter?.UpdatePausedState(isPaused);
        }
    }
}
