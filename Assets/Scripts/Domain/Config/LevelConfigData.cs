namespace GreenFactory.Domain
{
    public sealed class LevelConfigData
    {
        public string LevelId { get; }
        public string DisplayName { get; }
        public string ConfigVersion { get; }
        public int InitialGold { get; }
        public int BossTargetGold { get; }
        public int InitialScore { get; }
        public int OrganicCapacity { get; }
        public int RecyclableCapacity { get; }
        public int HazardousCapacity { get; }
        public int InitialBlockSlots { get; }
        public string WaveId { get; }
        public string BossId { get; }
        public string OrderBoardId { get; }

        public LevelConfigData(
            string levelId,
            string displayName,
            string configVersion,
            int initialGold,
            int bossTargetGold,
            int initialScore,
            int organicCapacity,
            int recyclableCapacity,
            int hazardousCapacity,
            int initialBlockSlots,
            string waveId,
            string bossId,
            string orderBoardId)
        {
            LevelId = levelId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            ConfigVersion = configVersion ?? string.Empty;
            InitialGold = initialGold;
            BossTargetGold = bossTargetGold;
            InitialScore = initialScore;
            OrganicCapacity = organicCapacity;
            RecyclableCapacity = recyclableCapacity;
            HazardousCapacity = hazardousCapacity;
            InitialBlockSlots = initialBlockSlots;
            WaveId = waveId ?? string.Empty;
            BossId = bossId ?? string.Empty;
            OrderBoardId = orderBoardId ?? string.Empty;
        }
    }
}
