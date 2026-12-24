using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class PooledTrashRecord
    {
        public TrashRuntimeItem Item { get; } = new TrashRuntimeItem();
        public Sprite Sprite { get; private set; }
        public long LeaseId { get; private set; }

        public void Assign(
            long itemId,
            long parentBaleId,
            TrashTypeData trashType,
            double spawnProgress,
            Sprite sprite,
            long leaseId)
        {
            Item.Initialize(itemId, parentBaleId, trashType.TrashId, trashType.Category, spawnProgress, leaseId);
            Sprite = sprite;
            LeaseId = leaseId;
        }

        public void ResetForPool()
        {
            Item.ResetForPool();
            Sprite = null;
            LeaseId = 0;
        }
    }
}
