namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class WaveRow
    {
        public int RowNumber { get; set; }
        public string WaveId { get; set; }
        public int BalesPerBurst { get; set; }
        public double BurstDurationSeconds { get; set; }
        public double RestSeconds { get; set; }
        public int TrashPerBale { get; set; }
        public int BaleTapCount { get; set; }
        public double BaleLifetimeSeconds { get; set; }
        public double TrashLifetimeSeconds { get; set; }
        public string TrashPoolId { get; set; }
        public bool RepeatForever { get; set; }
    }
}
