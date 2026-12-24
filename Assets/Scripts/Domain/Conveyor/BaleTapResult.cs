namespace GreenFactory.Domain
{
    public readonly struct BaleTapResult
    {
        public bool Accepted { get; }
        public bool JustBroken { get; }
        public int CurrentTaps { get; }
        public int MaxTaps { get; }
        public BaleState NewState { get; }
        public BaleTapRejectReason Reason { get; }

        public BaleTapResult(
            bool accepted,
            bool justBroken,
            int currentTaps,
            int maxTaps,
            BaleState newState,
            BaleTapRejectReason reason)
        {
            Accepted = accepted;
            JustBroken = justBroken;
            CurrentTaps = currentTaps;
            MaxTaps = maxTaps;
            NewState = newState;
            Reason = reason;
        }
    }
}
