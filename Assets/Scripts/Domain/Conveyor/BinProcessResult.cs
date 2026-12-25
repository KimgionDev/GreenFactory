namespace GreenFactory.Domain
{
    public readonly struct BinProcessResult
    {
        public bool Accepted { get; }
        public BinDropOutcome Outcome { get; }
        public string Reason { get; }
        public int GoldDelta { get; }
        public int ScoreDelta { get; }
        public TrashCategory Category { get; }
        public int NewBinCount { get; }
        public int BinCapacity { get; }

        public BinProcessResult(
            bool accepted,
            BinDropOutcome outcome,
            string reason,
            int goldDelta,
            int scoreDelta,
            TrashCategory category,
            int newBinCount,
            int binCapacity)
        {
            Accepted = accepted;
            Outcome = outcome;
            Reason = reason ?? string.Empty;
            GoldDelta = goldDelta;
            ScoreDelta = scoreDelta;
            Category = category;
            NewBinCount = newBinCount;
            BinCapacity = binCapacity;
        }
    }
}
