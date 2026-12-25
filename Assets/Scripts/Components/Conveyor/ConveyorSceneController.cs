using System;
using System.Collections.Generic;
using GreenFactory.Application;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class ConveyorSceneController : MonoBehaviour
    {
        [Header("Prefabs & Parents")]
        [SerializeField] private BaleView _balePrefab;
        [SerializeField] private TrashView _trashPrefab;
        [SerializeField] private Transform _baleContainer;
        [SerializeField] private Transform _trashContainer;

        [Header("Scene Views")]
        [SerializeField] private ConveyorLaneView _mainLane;
        [SerializeField] private ConveyorLaneView _subLane;
        [SerializeField] private DispenserView _dispenserView;
        [SerializeField] private BinView[] _binViews;
        [SerializeField] private DisposalPitView _disposalPitView;
        [SerializeField] private RobotArmView _robotArmView;
        [SerializeField] private TrashDragHandler _dragHandler;
        [SerializeField] private ConveyorSfxPlayer _sfxPlayer;

        [Header("Bale Sprites")]
        [SerializeField] private Sprite _baleIntactSprite;
        [SerializeField] private Sprite _baleCrackedSprite;

        private readonly List<BaleView> _activeBales = new List<BaleView>();
        private readonly List<TrashView> _activeTrash = new List<TrashView>();
        private readonly Stack<BaleView> _pooledBaleViews = new Stack<BaleView>();
        private readonly Stack<TrashView> _pooledTrashViews = new Stack<TrashView>();
        private readonly Dictionary<TrashCategory, BinView> _binsByCategory = new Dictionary<TrashCategory, BinView>();

        private SimulationClock _clock;
        private WaveStateMachine _waveStateMachine;
        private ConveyorSessionState _sessionState;
        private TrashFactory _trashFactory;
        private BalePool _balePool;
        private TrashPool _trashPool;
        private WaveConfigData _waveConfig;
        private ConveyorFeelSettings _feelSettings = ConveyorFeelSettings.CreateDefault();
        private bool _isInitialized;

        public event Action<WaveTickResult> OnWaveTicked;
        public event Action<bool> OnPauseChanged;

        public bool IsPaused => _clock != null && _clock.IsPaused;

        public void Initialize(
            SimulationClock clock,
            WaveStateMachine waveStateMachine,
            ConveyorSessionState sessionState,
            TrashFactory trashFactory,
            BalePool balePool,
            TrashPool trashPool,
            WaveConfigData waveConfig,
            ConveyorFeelSettings feelSettings,
            Camera worldCamera)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _waveStateMachine = waveStateMachine ?? throw new ArgumentNullException(nameof(waveStateMachine));
            _sessionState = sessionState ?? throw new ArgumentNullException(nameof(sessionState));
            _trashFactory = trashFactory ?? throw new ArgumentNullException(nameof(trashFactory));
            _balePool = balePool ?? throw new ArgumentNullException(nameof(balePool));
            _trashPool = trashPool ?? throw new ArgumentNullException(nameof(trashPool));
            _waveConfig = waveConfig ?? throw new ArgumentNullException(nameof(waveConfig));
            _feelSettings = feelSettings;

            _binsByCategory.Clear();
            if (_binViews != null)
            {
                for (int i = 0; i < _binViews.Length; i++)
                {
                    BinView bin = _binViews[i];
                    if (bin != null)
                    {
                        bin.Configure(bin.Category, _feelSettings);
                        _binsByCategory[bin.Category] = bin;
                    }
                }
            }

            if (_sfxPlayer != null)
            {
                _sfxPlayer.SetCoalesceMs(_feelSettings.SfxCoalesceMs);
            }

            if (_dragHandler != null)
            {
                _dragHandler.Initialize(
                    worldCamera,
                    _robotArmView,
                    _feelSettings,
                    HandleBaleTapped,
                    HandleTrashDroppedOnBin,
                    HandleTrashReleasedToConveyor,
                    () => _sfxPlayer?.PlayClawGrab());
            }

            _isInitialized = true;
        }

        private void OnDestroy()
        {
            Shutdown();
        }

        private void Update()
        {
            if (!_isInitialized)
            {
                return;
            }

            float deltaSeconds = Time.deltaTime;
            _clock.Advance(deltaSeconds);

            if (_mainLane != null)
            {
                _mainLane.AdvanceBeltVisual(deltaSeconds, _waveStateMachine.ConveyorSpeedMultiplier, _clock.IsPaused);
            }

            if (_subLane != null)
            {
                _subLane.AdvanceBeltVisual(deltaSeconds, _waveStateMachine.ConveyorSpeedMultiplier, _clock.IsPaused);
            }

            if (_clock.IsPaused)
            {
                return;
            }

            AdvanceBales(deltaSeconds);
            AdvanceTrash(deltaSeconds);

            WaveTickResult tickResult = _waveStateMachine.Tick(
                deltaSeconds,
                _activeBales.Count,
                _activeTrash.Count);

            if (tickResult.BurstStarted)
            {
                _sfxPlayer?.PlayWaveStart();
            }

            for (int i = 0; i < tickResult.BalesToSpawn; i++)
            {
                SpawnBale();
            }

            OnWaveTicked?.Invoke(tickResult);
        }

        public void TogglePause()
        {
            if (!_isInitialized)
            {
                return;
            }

            bool nextPaused = !_clock.IsPaused;
            _clock.SetPaused(nextPaused);
            if (nextPaused)
            {
                _waveStateMachine.Pause();
            }
            else
            {
                _waveStateMachine.Resume();
            }

            _dragHandler?.SetPaused(nextPaused);
            OnPauseChanged?.Invoke(nextPaused);
        }

        public void SkipRest()
        {
            if (!_isInitialized || _clock.IsPaused)
            {
                return;
            }

            WaveTickResult result = _waveStateMachine.SkipRest();
            if (result.BurstStarted)
            {
                _sfxPlayer?.PlayWaveStart();
            }

            OnWaveTicked?.Invoke(result);
        }

        public void Shutdown()
        {
            _isInitialized = false;
            _dragHandler?.CancelActiveDragPenaltyFree();

            for (int i = _activeBales.Count - 1; i >= 0; i--)
            {
                ReturnBaleView(_activeBales[i]);
            }

            _activeBales.Clear();

            for (int i = _activeTrash.Count - 1; i >= 0; i--)
            {
                ReturnTrashView(_activeTrash[i]);
            }

            _activeTrash.Clear();
        }

        private void SpawnBale()
        {
            if (_balePrefab == null || _mainLane == null)
            {
                return;
            }

            BaleHealth health = _balePool.Rent(_waveConfig.BaleTapCount, out long leaseId);
            BaleView view = RentBaleView();
            view.Bind(health, leaseId, _baleIntactSprite, _baleCrackedSprite, _feelSettings);
            view.transform.position = _mainLane.GetWorldPosition(0.0);
            _activeBales.Add(view);
            _dispenserView?.PlaySpawnRecoil();
        }

        private void AdvanceBales(float deltaSeconds)
        {
            double speed = _waveStateMachine.ConveyorSpeedMultiplier;
            double deltaProgress = (deltaSeconds * speed) / Math.Max(0.1, _waveConfig.BaleLifetimeSeconds);

            for (int i = _activeBales.Count - 1; i >= 0; i--)
            {
                BaleView baleView = _activeBales[i];
                if (baleView.Health == null || baleView.Health.IsTerminal)
                {
                    continue;
                }

                baleView.AdvanceAnimation(deltaSeconds, _clock.IsPaused);
                baleView.Progress = Math.Min(1.0, baleView.Progress + deltaProgress);
                if (_mainLane != null)
                {
                    baleView.transform.position = _mainLane.GetWorldPosition(baleView.Progress);
                }

                if (baleView.Progress >= 1.0)
                {
                    if (_sessionState.ApplyBalePitPenalty(baleView.Health))
                    {
                        _activeBales.RemoveAt(i);
                        _disposalPitView?.NotifyPitFall();
                        _sfxPlayer?.PlayPitFall();
                        GameLog.D("Drag", "pit_fall", $"bale={baleView.Health.BaleId} gold={_sessionState.Gold}");
                        long expectedLease = baleView.LeaseId;
                        BaleHealth healthRef = baleView.Health;
                        baleView.PlayPitFall(() =>
                        {
                            if (_balePool.IsLeaseValid(healthRef, expectedLease))
                            {
                                ReturnBaleView(baleView);
                            }
                        });
                    }
                }
            }
        }

        private void AdvanceTrash(float deltaSeconds)
        {
            double speed = _waveStateMachine.ConveyorSpeedMultiplier;
            double deltaProgress = (deltaSeconds * speed) / Math.Max(0.1, _waveConfig.TrashLifetimeSeconds);

            for (int i = _activeTrash.Count - 1; i >= 0; i--)
            {
                TrashView trashView = _activeTrash[i];
                TrashRuntimeItem item = trashView.Record?.Item;
                if (item == null || item.State != TrashLifecycleState.OnConveyor)
                {
                    continue;
                }

                item.AdvanceProgress(deltaProgress);
                if (!trashView.IsPlayingBurstArc && !trashView.IsPlayingReturnTween && _subLane != null)
                {
                    trashView.transform.position = _subLane.GetWorldPosition(item.Progress);
                }

                if (item.Progress >= 1.0)
                {
                    if (_sessionState.ApplyTrashPitPenalty(item))
                    {
                        _activeTrash.RemoveAt(i);
                        _disposalPitView?.NotifyPitFall();
                        _sfxPlayer?.PlayPitFall();
                        GameLog.D("Drag", "pit_fall", $"trash={item.TrashId} id={item.ItemId} gold={_sessionState.Gold}");
                        PooledTrashRecord recordRef = trashView.Record;
                        long expectedLease = recordRef.LeaseId;
                        trashView.PlayPitFall(() =>
                        {
                            if (_trashPool.IsLeaseValid(recordRef, expectedLease))
                            {
                                ReturnTrashView(trashView);
                            }
                        });
                    }
                }
            }
        }

        private void HandleBaleTapped(BaleView baleView)
        {
            if (baleView == null || baleView.Health == null || !_balePool.IsLeaseValid(baleView.Health, baleView.LeaseId))
            {
                return;
            }

            BaleTapResult result = baleView.Health.TryTap();
            if (!result.Accepted)
            {
                return;
            }

            if (result.JustBroken)
            {
                _sfxPlayer?.PlayBaleBreak();
                _activeBales.Remove(baleView);
                SpawnTrashFromBale(baleView);

                BaleHealth healthRef = baleView.Health;
                long expectedLease = baleView.LeaseId;
                baleView.PlayBreak(() =>
                {
                    if (_balePool.IsLeaseValid(healthRef, expectedLease))
                    {
                        ReturnBaleView(baleView);
                    }
                });
            }
            else
            {
                _sfxPlayer?.PlayBaleTap();
                baleView.PlayTapHit();
            }
        }

        private void SpawnTrashFromBale(BaleView baleView)
        {
            if (_trashPrefab == null || _subLane == null)
            {
                return;
            }

            IReadOnlyList<PooledTrashRecord> spawned = _trashFactory.SpawnBaleLoot(
                baleView.Health.BaleId,
                _waveConfig.TrashPoolId,
                _waveConfig.TrashPerBale,
                baleView.Progress);

            Vector3 origin = baleView.transform.position;
            for (int i = 0; i < spawned.Count; i++)
            {
                PooledTrashRecord record = spawned[i];
                TrashView trashView = RentTrashView();
                trashView.Bind(record, _feelSettings, 10 + i);
                Vector3 targetPos = _subLane.GetWorldPosition(record.Item.Progress)
                    + new Vector3(UnityEngine.Random.Range(-0.25f, 0.25f), UnityEngine.Random.Range(-0.15f, 0.15f), 0f);
                trashView.PlayBurstArc(origin, targetPos);
                _activeTrash.Add(trashView);
            }
        }

        private void HandleTrashDroppedOnBin(TrashView trashView, BinView binView)
        {
            if (trashView == null || trashView.Record == null || binView == null)
            {
                return;
            }

            TrashRuntimeItem item = trashView.Record.Item;
            BinProcessResult result = _sessionState.TryDropIntoBin(item, binView.Category);
            binView.UpdateCapacityState(
                _sessionState.IsBinWarning(binView.Category),
                _sessionState.IsBinFull(binView.Category));

            if (result.Outcome == BinDropOutcome.Stored)
            {
                _sfxPlayer?.PlayBinCorrect();
                binView.PlayAcceptFeedback();
                _activeTrash.Remove(trashView);

                PooledTrashRecord recordRef = trashView.Record;
                long expectedLease = recordRef.LeaseId;
                trashView.PlayStoreIntoBin(binView.DropPosition, () =>
                {
                    if (_trashPool.IsLeaseValid(recordRef, expectedLease))
                    {
                        ReturnTrashView(trashView);
                    }
                });
                return;
            }

            if (result.Outcome == BinDropOutcome.WrongCategory)
            {
                _sfxPlayer?.PlayBinWrong();
                binView.PlayWrongFeedback();
                GameLog.D("Drag", "wrong_drop", $"trash={item.TrashId} bin={binView.Category} gold={_sessionState.Gold}");
            }
            else if (result.Outcome == BinDropOutcome.BinFull)
            {
                _sfxPlayer?.PlayBinFull();
                binView.PlayFullFeedback();
            }

            HandleTrashReleasedToConveyor(trashView);
        }

        private void HandleTrashReleasedToConveyor(TrashView trashView)
        {
            if (trashView == null || trashView.Record == null || _subLane == null)
            {
                return;
            }

            Vector3 targetPos = _subLane.GetWorldPosition(trashView.Record.Item.Progress);
            trashView.PlayReturnToConveyor(targetPos, null);
        }

        private BaleView RentBaleView()
        {
            BaleView view = _pooledBaleViews.Count > 0
                ? _pooledBaleViews.Pop()
                : Instantiate(_balePrefab, _baleContainer);
            view.gameObject.SetActive(true);
            return view;
        }

        private void ReturnBaleView(BaleView view)
        {
            if (view == null)
            {
                return;
            }

            if (view.Health != null)
            {
                _balePool.Release(view.Health);
            }

            view.ResetVisualForPool();
            view.gameObject.SetActive(false);
            _pooledBaleViews.Push(view);
        }

        private TrashView RentTrashView()
        {
            TrashView view = _pooledTrashViews.Count > 0
                ? _pooledTrashViews.Pop()
                : Instantiate(_trashPrefab, _trashContainer);
            view.gameObject.SetActive(true);
            return view;
        }

        private void ReturnTrashView(TrashView view)
        {
            if (view == null)
            {
                return;
            }

            if (view.Record != null)
            {
                _trashPool.Release(view.Record);
            }

            view.ResetVisualForPool();
            view.gameObject.SetActive(false);
            _pooledTrashViews.Push(view);
        }
    }
}
