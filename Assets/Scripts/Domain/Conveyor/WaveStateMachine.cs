using System;

namespace GreenFactory.Domain
{
    /// <summary>
    /// Pure domain state machine governing wave bursts, drain, rest countdowns, speed scaling, and pause/resume.
    /// </summary>
    public sealed class WaveStateMachine
    {
        private const double IntervalEpsilon = 1e-9;

        private readonly WaveConfigData _waveConfig;
        private readonly GameplayRulesData _gameplayRules;

        private int _balesSpawnedInBurst;
        private double _spawnIntervalProgress;

        public WavePhase CurrentPhase { get; private set; }
        public WavePhase PausedFromPhase { get; private set; }
        public int BurstIndex { get; private set; }
        public double ConveyorSpeedMultiplier { get; private set; }
        public double BaseSpawnIntervalSeconds { get; }
        public double EffectiveSpawnIntervalSeconds => BaseSpawnIntervalSeconds / ConveyorSpeedMultiplier;
        public double RemainingRestSeconds { get; private set; }
        public bool IsRestWarningActive { get; private set; }
        public bool IsPaused => CurrentPhase == WavePhase.Paused;

        public WaveStateMachine(WaveConfigData waveConfig, GameplayRulesData gameplayRules)
        {
            _waveConfig = waveConfig ?? throw new ArgumentNullException(nameof(waveConfig));
            _gameplayRules = gameplayRules ?? throw new ArgumentNullException(nameof(gameplayRules));

            if (_waveConfig.BalesPerBurst <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(waveConfig), "BalesPerBurst must be greater than zero.");
            }

            if (_waveConfig.BurstDurationSeconds <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(waveConfig), "BurstDurationSeconds must be greater than zero.");
            }

            if (_waveConfig.TrashLifetimeSeconds <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(waveConfig), "TrashLifetimeSeconds must be greater than zero.");
            }

            if (_waveConfig.RestSeconds < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(waveConfig), "RestSeconds cannot be negative.");
            }

            BaseSpawnIntervalSeconds = _waveConfig.BurstDurationSeconds / _waveConfig.BalesPerBurst;
            ConveyorSpeedMultiplier = 1.0;
            BurstIndex = 1;
            CurrentPhase = WavePhase.NormalBurst;
            PausedFromPhase = WavePhase.NormalBurst;
            _balesSpawnedInBurst = 0;
            _spawnIntervalProgress = 1.0;
            RemainingRestSeconds = 0.0;
            IsRestWarningActive = false;
        }

        public void SetConveyorSpeedMultiplier(double multiplier)
        {
            if (double.IsNaN(multiplier) || double.IsInfinity(multiplier) || multiplier <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier), "ConveyorSpeedMultiplier must be finite and greater than zero.");
            }

            ConveyorSpeedMultiplier = multiplier;
        }

        public double ClampTrashSpawnProgress(double baleProgress)
        {
            if (double.IsNaN(baleProgress) || baleProgress <= 0.0)
            {
                return 0.0;
            }

            double maxProgress = _gameplayRules.MaxTrashSpawnProgress;
            return baleProgress >= maxProgress ? maxProgress : baleProgress;
        }

        public double CalculateRemainingTrashLifetimeSeconds(double baleProgress)
        {
            double clamped = ClampTrashSpawnProgress(baleProgress);
            return _waveConfig.TrashLifetimeSeconds * (1.0 - clamped) / ConveyorSpeedMultiplier;
        }

        public void Pause()
        {
            if (CurrentPhase == WavePhase.Paused)
            {
                return;
            }

            PausedFromPhase = CurrentPhase;
            CurrentPhase = WavePhase.Paused;
        }

        public void Resume()
        {
            if (CurrentPhase != WavePhase.Paused)
            {
                return;
            }

            CurrentPhase = PausedFromPhase;
        }

        public WaveTickResult SkipRest()
        {
            if (CurrentPhase != WavePhase.NormalRest)
            {
                return new WaveTickResult(
                    balesToSpawn: 0,
                    enteredDrain: false,
                    restStarted: false,
                    restWarningEntered: false,
                    restEnded: false,
                    restWasSkipped: false,
                    autoClosePanelsRequested: false,
                    burstStarted: false,
                    currentPhase: CurrentPhase,
                    burstIndex: BurstIndex);
            }

            RemainingRestSeconds = 0.0;
            IsRestWarningActive = false;
            BurstIndex++;
            StartNormalBurst();

            return new WaveTickResult(
                balesToSpawn: 0,
                enteredDrain: false,
                restStarted: false,
                restWarningEntered: false,
                restEnded: true,
                restWasSkipped: true,
                autoClosePanelsRequested: true,
                burstStarted: true,
                currentPhase: CurrentPhase,
                burstIndex: BurstIndex);
        }

        public WaveTickResult Tick(double deltaSeconds, int activeBaleCount, int activeTrashCount)
        {
            if (double.IsNaN(deltaSeconds) || double.IsInfinity(deltaSeconds) || deltaSeconds < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds), "Delta seconds must be non-negative and finite.");
            }

            if (CurrentPhase == WavePhase.Paused)
            {
                return new WaveTickResult(
                    balesToSpawn: 0,
                    enteredDrain: false,
                    restStarted: false,
                    restWarningEntered: false,
                    restEnded: false,
                    restWasSkipped: false,
                    autoClosePanelsRequested: false,
                    burstStarted: false,
                    currentPhase: CurrentPhase,
                    burstIndex: BurstIndex);
            }

            int balesToSpawn = 0;
            bool enteredDrain = false;
            bool restStarted = false;
            bool restWarningEntered = false;
            bool restEnded = false;
            bool autoClosePanelsRequested = false;
            bool burstStarted = false;

            if (CurrentPhase == WavePhase.NormalBurst)
            {
                _spawnIntervalProgress += deltaSeconds / EffectiveSpawnIntervalSeconds;

                while (_spawnIntervalProgress >= 1.0 - IntervalEpsilon &&
                       _balesSpawnedInBurst < _waveConfig.BalesPerBurst)
                {
                    _spawnIntervalProgress = Math.Max(0.0, _spawnIntervalProgress - 1.0);
                    balesToSpawn++;
                    _balesSpawnedInBurst++;
                }

                if (_balesSpawnedInBurst >= _waveConfig.BalesPerBurst)
                {
                    CurrentPhase = WavePhase.Drain;
                    _spawnIntervalProgress = 0.0;
                    enteredDrain = true;
                }
            }
            else if (CurrentPhase == WavePhase.Drain)
            {
                if (activeBaleCount <= 0 && activeTrashCount <= 0)
                {
                    CurrentPhase = WavePhase.NormalRest;
                    RemainingRestSeconds = Math.Max(0.0, _waveConfig.RestSeconds);
                    IsRestWarningActive = false;
                    restStarted = true;
                }
            }
            else if (CurrentPhase == WavePhase.NormalRest)
            {
                double restOvershootSeconds = Math.Max(0.0, deltaSeconds - RemainingRestSeconds);
                RemainingRestSeconds = Math.Max(0.0, RemainingRestSeconds - deltaSeconds);

                if (!IsRestWarningActive && RemainingRestSeconds <= _gameplayRules.RestWarningSeconds)
                {
                    IsRestWarningActive = true;
                    restWarningEntered = true;
                }

                if (RemainingRestSeconds <= 0.0)
                {
                    IsRestWarningActive = false;
                    restEnded = true;
                    autoClosePanelsRequested = true;
                    BurstIndex++;
                    StartNormalBurst();
                    _spawnIntervalProgress += restOvershootSeconds / EffectiveSpawnIntervalSeconds;
                    burstStarted = true;
                }
            }

            return new WaveTickResult(
                balesToSpawn: balesToSpawn,
                enteredDrain: enteredDrain,
                restStarted: restStarted,
                restWarningEntered: restWarningEntered,
                restEnded: restEnded,
                restWasSkipped: false,
                autoClosePanelsRequested: autoClosePanelsRequested,
                burstStarted: burstStarted,
                currentPhase: CurrentPhase,
                burstIndex: BurstIndex);
        }

        private void StartNormalBurst()
        {
            CurrentPhase = WavePhase.NormalBurst;
            _balesSpawnedInBurst = 0;
            _spawnIntervalProgress = 1.0;
        }
    }
}
