using System;
using GreenFactory.Domain;

namespace GreenFactory.Components
{
    public sealed class BalePool
    {
        private readonly ConveyorObjectPool<BaleHealth> _pool;
        private long _nextBaleId = 1;

        public int ActiveCount => _pool.ActiveCount;
        public int AvailableCount => _pool.AvailableCount;

        public BalePool(Action<BaleHealth> onBeforeReturn = null)
        {
            _pool = new ConveyorObjectPool<BaleHealth>(
                () => new BaleHealth(),
                bale =>
                {
                    onBeforeReturn?.Invoke(bale);
                    bale.ResetForPool();
                });
        }

        public BaleHealth Rent(int maxTaps)
        {
            return Rent(maxTaps, out _);
        }

        public BaleHealth Rent(int maxTaps, out long leaseId)
        {
            if (maxTaps <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxTaps), "MaxTaps must be greater than zero.");
            }

            BaleHealth bale = _pool.Rent(out leaseId);
            long baleId = _nextBaleId++;
            bale.Reset(baleId, maxTaps);
            return bale;
        }

        public void Release(BaleHealth bale)
        {
            _pool.Release(bale);
        }

        public bool IsLeaseValid(BaleHealth bale, long expectedLeaseId)
        {
            return _pool.IsLeaseValid(bale, expectedLeaseId);
        }
    }
}
