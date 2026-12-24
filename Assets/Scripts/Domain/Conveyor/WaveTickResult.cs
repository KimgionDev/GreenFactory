namespace GreenFactory.Domain
{
    public readonly struct WaveTickResult
    {
        public int BalesToSpawn { get; }
        public bool EnteredDrain { get; }
        public bool RestStarted { get; }
        public bool RestWarningEntered { get; }
        public bool RestEnded { get; }
        public bool RestWasSkipped { get; }
        public bool AutoClosePanelsRequested { get; }
        public bool BurstStarted { get; }
        public WavePhase CurrentPhase { get; }
        public int BurstIndex { get; }

        public WaveTickResult(
            int balesToSpawn,
            bool enteredDrain,
            bool restStarted,
            bool restWarningEntered,
            bool restEnded,
            bool restWasSkipped,
            bool autoClosePanelsRequested,
            bool burstStarted,
            WavePhase currentPhase,
            int burstIndex)
        {
            BalesToSpawn = balesToSpawn;
            EnteredDrain = enteredDrain;
            RestStarted = restStarted;
            RestWarningEntered = restWarningEntered;
            RestEnded = restEnded;
            RestWasSkipped = restWasSkipped;
            AutoClosePanelsRequested = autoClosePanelsRequested;
            BurstStarted = burstStarted;
            CurrentPhase = currentPhase;
            BurstIndex = burstIndex;
        }
    }
}
