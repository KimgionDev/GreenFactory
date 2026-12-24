using System;

namespace GreenFactory.Domain
{
    public sealed class BaleHealth
    {
        public long BaleId { get; private set; }
        public int MaxTaps { get; private set; }
        public int CurrentTaps { get; private set; }
        public BaleState State { get; private set; }
        public bool IsTerminal => State == BaleState.Broken || State == BaleState.FallenToPit;

        public BaleHealth()
        {
            MaxTaps = 1;
            State = BaleState.Intact;
        }

        public BaleHealth(long baleId, int maxTaps)
        {
            Reset(baleId, maxTaps);
        }

        public void Reset(long baleId, int maxTaps)
        {
            if (maxTaps <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxTaps), "MaxTaps must be greater than zero.");
            }

            BaleId = baleId;
            MaxTaps = maxTaps;
            CurrentTaps = 0;
            State = BaleState.Intact;
        }

        public void ResetForPool()
        {
            BaleId = 0;
            CurrentTaps = 0;
            MaxTaps = 1;
            State = BaleState.Intact;
        }

        public BaleTapResult TryTap()
        {
            if (State == BaleState.Broken)
            {
                return new BaleTapResult(false, false, CurrentTaps, MaxTaps, State, BaleTapRejectReason.AlreadyBroken);
            }

            if (State == BaleState.FallenToPit)
            {
                return new BaleTapResult(false, false, CurrentTaps, MaxTaps, State, BaleTapRejectReason.AlreadyFallen);
            }

            CurrentTaps++;
            if (CurrentTaps >= MaxTaps)
            {
                State = BaleState.Broken;
                return new BaleTapResult(true, true, CurrentTaps, MaxTaps, State, BaleTapRejectReason.None);
            }

            State = BaleState.Cracked;
            return new BaleTapResult(true, false, CurrentTaps, MaxTaps, State, BaleTapRejectReason.None);
        }

        public bool TryMarkFallenToPit()
        {
            if (IsTerminal)
            {
                return false;
            }

            State = BaleState.FallenToPit;
            return true;
        }
    }
}
