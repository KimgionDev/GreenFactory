namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class UpgradeRow
    {
        public int RowNumber { get; set; }
        public string UpgradeId { get; set; }
        public string Category { get; set; }
        public int TargetLevel { get; set; }
        public int GoldCost { get; set; }
        public int CapacityAdded { get; set; }
        public int BlockSlotsAdded { get; set; }
        public int WorkerCountAdded { get; set; }
        public double WorkerCycleSeconds { get; set; }
        public double ConveyorSpeedMultiplier { get; set; }
    }
}
