namespace GreenFactory.Domain
{
    public sealed class UpgradeConfigData
    {
        public string UpgradeId { get; }
        public string Category { get; }
        public int TargetLevel { get; }
        public int GoldCost { get; }
        public int CapacityAdded { get; }
        public int BlockSlotsAdded { get; }
        public int WorkerCountAdded { get; }
        public double WorkerCycleSeconds { get; }
        public double ConveyorSpeedMultiplier { get; }

        public UpgradeConfigData(
            string upgradeId,
            string category,
            int targetLevel,
            int goldCost,
            int capacityAdded,
            int blockSlotsAdded,
            int workerCountAdded,
            double workerCycleSeconds,
            double conveyorSpeedMultiplier)
        {
            UpgradeId = upgradeId ?? string.Empty;
            Category = category ?? string.Empty;
            TargetLevel = targetLevel;
            GoldCost = goldCost;
            CapacityAdded = capacityAdded;
            BlockSlotsAdded = blockSlotsAdded;
            WorkerCountAdded = workerCountAdded;
            WorkerCycleSeconds = workerCycleSeconds;
            ConveyorSpeedMultiplier = conveyorSpeedMultiplier;
        }
    }
}
