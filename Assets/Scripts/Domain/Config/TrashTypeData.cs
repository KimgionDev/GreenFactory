using System;

namespace GreenFactory.Domain
{
    /// <summary>
    /// Immutable metadata for a trash item type without any UnityEngine references.
    /// </summary>
    public sealed class TrashTypeData
    {
        public string TrashId { get; }
        public string DisplayName { get; }
        public TrashCategory Category { get; }
        public int ScrapGoldPerItem { get; }
        public int DisposalGoldPerItem { get; }
        public int BlockSize { get; }
        public int BlocksPerSlot { get; }

        public TrashTypeData(
            string trashId,
            string displayName,
            TrashCategory category,
            int scrapGoldPerItem,
            int disposalGoldPerItem,
            int blockSize,
            int blocksPerSlot)
        {
            if (string.IsNullOrWhiteSpace(trashId))
            {
                throw new ArgumentException("TrashId cannot be null or whitespace.", nameof(trashId));
            }

            TrashId = trashId;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? trashId : displayName;
            Category = category;
            ScrapGoldPerItem = scrapGoldPerItem;
            DisposalGoldPerItem = disposalGoldPerItem;
            BlockSize = blockSize;
            BlocksPerSlot = blocksPerSlot;
        }

        public TrashTypeData(
            string trashId,
            string displayName,
            TrashCategory category,
            int baseSellValue,
            float weight = 1f)
            : this(trashId, displayName, category, baseSellValue, 0, 16, 8)
        {
        }
    }
}
