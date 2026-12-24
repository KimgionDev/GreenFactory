using System;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class TrashPool
    {
        private readonly ConveyorObjectPool<PooledTrashRecord> _pool;
        private long _nextItemId = 1;

        public int ActiveCount => _pool.ActiveCount;
        public int AvailableCount => _pool.AvailableCount;

        public TrashPool(Action<PooledTrashRecord> onBeforeReturn = null)
        {
            _pool = new ConveyorObjectPool<PooledTrashRecord>(
                () => new PooledTrashRecord(),
                record =>
                {
                    onBeforeReturn?.Invoke(record);
                    record.ResetForPool();
                });
        }

        public PooledTrashRecord Rent(
            long parentBaleId,
            TrashTypeData trashType,
            double spawnProgress,
            Sprite sprite)
        {
            if (trashType == null)
            {
                throw new ArgumentNullException(nameof(trashType));
            }

            PooledTrashRecord record = _pool.Rent(out long leaseId);
            long itemId = _nextItemId++;
            record.Assign(itemId, parentBaleId, trashType, spawnProgress, sprite, leaseId);
            return record;
        }

        public void Release(PooledTrashRecord record)
        {
            _pool.Release(record);
        }

        public bool IsLeaseValid(PooledTrashRecord record, long expectedLeaseId)
        {
            return _pool.IsLeaseValid(record, expectedLeaseId);
        }
    }
}
