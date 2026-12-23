namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class LevelRow
    {
        public int RowNumber { get; set; }
        public string LevelId { get; set; }
        public string DisplayName { get; set; }
        public string ConfigVersion { get; set; }
        public int InitialGold { get; set; }
        public int BossTargetGold { get; set; }
        public int InitialScore { get; set; }
        public int OrganicCapacity { get; set; }
        public int RecyclableCapacity { get; set; }
        public int HazardousCapacity { get; set; }
        public int InitialBlockSlots { get; set; }
        public string WaveId { get; set; }
        public string BossId { get; set; }
        public string OrderBoardId { get; set; }
    }
}
