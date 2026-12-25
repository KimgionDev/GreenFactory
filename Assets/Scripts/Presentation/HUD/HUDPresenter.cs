using System;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Domain;

namespace GreenFactory.Presentation
{
    public sealed class HUDPresenter : IDisposable
    {
        private readonly IHUDView _view;
        private readonly IGameConfigProvider _configProvider;
        private readonly ConveyorSessionState _sessionState;
        private readonly Action _onSkipRestRequested;
        private readonly Action _onPauseToggleRequested;

        private bool _isSubscribed;
        private bool _isDisposed;

        public GameConfigSnapshot LoadedConfig { get; private set; }

        public HUDPresenter(
            IHUDView view,
            IGameConfigProvider configProvider,
            ConveyorSessionState sessionState,
            Action onSkipRestRequested = null,
            Action onPauseToggleRequested = null)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _configProvider = configProvider ?? throw new ArgumentNullException(nameof(configProvider));
            _sessionState = sessionState ?? throw new ArgumentNullException(nameof(sessionState));
            _onSkipRestRequested = onSkipRestRequested;
            _onPauseToggleRequested = onPauseToggleRequested;

            Subscribe();
        }

        public async Task InitializeAsync(CancellationToken ct = default)
        {
            if (_isDisposed)
            {
                return;
            }

            LoadedConfig = await _configProvider.LoadAsync(ct);
            if (_isDisposed)
            {
                return;
            }

            RefreshAllFromSession();
        }

        public void RefreshAllFromSession()
        {
            if (_isDisposed)
            {
                return;
            }

            _view.SetGold(_sessionState.Gold);
            _view.SetScore(_sessionState.Score);
            PushBinCapacity(TrashCategory.Organic);
            PushBinCapacity(TrashCategory.Recyclable);
            PushBinCapacity(TrashCategory.Hazardous);
            _view.SetPausedOverlay(false);
        }

        public void UpdateWaveState(WavePhase phase, int burstIndex, double remainingRestSeconds, bool isRestWarning)
        {
            if (_isDisposed)
            {
                return;
            }

            _view.SetBurstIndex(burstIndex);
            _view.SetPhaseText(FormatPhaseText(phase));

            bool inRest = phase == WavePhase.NormalRest || phase == WavePhase.BossRest;
            _view.SetRestCountdown(remainingRestSeconds, visible: inRest, isWarning: isRestWarning);
            _view.SetSkipRestVisible(inRest);
        }

        public void UpdatePausedState(bool isPaused)
        {
            if (_isDisposed)
            {
                return;
            }

            _view.SetPausedOverlay(isPaused);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed)
            {
                return;
            }

            _sessionState.OnGoldChanged += HandleGoldChanged;
            _sessionState.OnScoreChanged += HandleScoreChanged;
            _sessionState.OnBinCountChanged += HandleBinCountChanged;

            _view.OnSkipRestClicked += HandleSkipRestClicked;
            _view.OnPauseClicked += HandlePauseToggleClicked;
            _view.OnResumeClicked += HandlePauseToggleClicked;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed)
            {
                return;
            }

            _sessionState.OnGoldChanged -= HandleGoldChanged;
            _sessionState.OnScoreChanged -= HandleScoreChanged;
            _sessionState.OnBinCountChanged -= HandleBinCountChanged;

            _view.OnSkipRestClicked -= HandleSkipRestClicked;
            _view.OnPauseClicked -= HandlePauseToggleClicked;
            _view.OnResumeClicked -= HandlePauseToggleClicked;
            _isSubscribed = false;
        }

        private void PushBinCapacity(TrashCategory category)
        {
            _view.SetBinCapacity(
                category,
                _sessionState.GetBinCount(category),
                _sessionState.GetBinCapacity(category),
                _sessionState.IsBinWarning(category),
                _sessionState.IsBinFull(category));
        }

        private void HandleGoldChanged(int oldGold, int newGold, int delta) => _view.SetGold(newGold);
        private void HandleScoreChanged(int oldScore, int newScore, int delta) => _view.SetScore(newScore);

        private void HandleBinCountChanged(
            TrashCategory category,
            int count,
            int capacity,
            bool isWarning,
            bool isFull)
        {
            _view.SetBinCapacity(category, count, capacity, isWarning, isFull);
        }

        private void HandleSkipRestClicked() => _onSkipRestRequested?.Invoke();
        private void HandlePauseToggleClicked() => _onPauseToggleRequested?.Invoke();

        private static string FormatPhaseText(WavePhase phase)
        {
            return phase switch
            {
                WavePhase.NormalBurst => "Sorting",
                WavePhase.Drain => "Clearing",
                WavePhase.NormalRest => "Rest",
                WavePhase.BossCountdown => "Boss Incoming",
                WavePhase.BossBurst => "Boss Wave",
                WavePhase.BossDrain => "Boss Drain",
                WavePhase.BossRest => "Boss Rest",
                WavePhase.Paused => "Paused",
                _ => phase.ToString()
            };
        }
    }
}
