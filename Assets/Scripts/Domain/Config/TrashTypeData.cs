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
        public int BaseSellValue { get; }
        public float Weight { get; }

        public TrashTypeData(
            string trashId,
            string displayName,
            TrashCategory category,
            int baseSellValue,
            float weight = 1f)
        {
            if (string.IsNullOrWhiteSpace(trashId))
            {
                throw new ArgumentException("TrashId cannot be null or whitespace.", nameof(trashId));
            }

            TrashId = trashId;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? trashId : displayName;
            Category = category;
            BaseSellValue = baseSellValue;
            Weight = weight;
        }
    }
}
