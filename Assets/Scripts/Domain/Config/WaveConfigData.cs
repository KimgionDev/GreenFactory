namespace GreenFactory.Domain
{
    public sealed class WaveConfigData
    {
        public string WaveId { get; }
        public int BalesPerBurst { get; }
        public double BurstDurationSeconds { get; }
        public double RestSeconds { get; }
        public int TrashPerBale { get; }
        public int BaleTapCount { get; }
        public double BaleLifetimeSeconds { get; }
        public double TrashLifetimeSeconds { get; }
        public string TrashPoolId { get; }
        public bool RepeatForever { get; }

        public WaveConfigData(
            string waveId,
            int balesPerBurst,
            double burstDurationSeconds,
            double restSeconds,
            int trashPerBale,
            int baleTapCount,
            double baleLifetimeSeconds,
            double trashLifetimeSeconds,
            string trashPoolId,
            bool repeatForever)
        {
            WaveId = waveId ?? string.Empty;
            BalesPerBurst = balesPerBurst;
            BurstDurationSeconds = burstDurationSeconds;
            RestSeconds = restSeconds;
            TrashPerBale = trashPerBale;
            BaleTapCount = baleTapCount;
            BaleLifetimeSeconds = baleLifetimeSeconds;
            TrashLifetimeSeconds = trashLifetimeSeconds;
            TrashPoolId = trashPoolId ?? string.Empty;
            RepeatForever = repeatForever;
        }
    }
}
