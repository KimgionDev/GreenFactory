using System;
using System.Collections.Generic;

namespace GreenFactory.Domain
{
    public static class WeightedTrashSelector
    {
        public static TrashTypeData SelectTrashType(
            GameConfigSnapshot snapshot,
            string poolId,
            Func<double> nextUnitDouble)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            if (string.IsNullOrWhiteSpace(poolId))
            {
                throw new ArgumentException("PoolId cannot be null or whitespace.", nameof(poolId));
            }

            if (nextUnitDouble == null)
            {
                throw new ArgumentNullException(nameof(nextUnitDouble));
            }

            IReadOnlyList<TrashPoolEntryData> entries = snapshot.GetTrashPoolEntries(poolId);
            if (entries.Count == 0)
            {
                throw new InvalidOperationException($"Trash pool '{poolId}' is empty or does not exist.");
            }

            double totalWeight = 0.0;
            TrashPoolEntryData lastPositiveEntry = null;
            for (int i = 0; i < entries.Count; i++)
            {
                TrashPoolEntryData entry = entries[i];
                if (double.IsNaN(entry.Weight) || double.IsInfinity(entry.Weight) || entry.Weight < 0.0)
                {
                    throw new InvalidOperationException($"Trash pool '{poolId}' contains invalid weight {entry.Weight} for '{entry.TrashId}'.");
                }

                if (entry.Weight > 0.0)
                {
                    totalWeight += entry.Weight;
                    lastPositiveEntry = entry;
                }
            }

            if (double.IsNaN(totalWeight) || double.IsInfinity(totalWeight) || totalWeight <= 0.0 || lastPositiveEntry == null)
            {
                throw new InvalidOperationException($"Trash pool '{poolId}' must have a finite positive total weight.");
            }

            double unit = nextUnitDouble();
            if (double.IsNaN(unit) || double.IsInfinity(unit))
            {
                throw new ArgumentOutOfRangeException(nameof(nextUnitDouble), "Random unit value must be finite.");
            }

            if (unit < 0.0)
            {
                unit = 0.0;
            }
            else if (unit >= 1.0)
            {
                unit = 1.0 - 1e-12;
            }

            double target = unit * totalWeight;
            double cumulative = 0.0;
            TrashPoolEntryData selectedEntry = lastPositiveEntry;

            for (int i = 0; i < entries.Count; i++)
            {
                TrashPoolEntryData entry = entries[i];
                if (entry.Weight <= 0.0)
                {
                    continue;
                }

                cumulative += entry.Weight;
                if (target < cumulative)
                {
                    selectedEntry = entry;
                    break;
                }
            }

            if (!snapshot.TryGetTrashType(selectedEntry.TrashId, out TrashTypeData trashType))
            {
                throw new InvalidOperationException($"TrashId '{selectedEntry.TrashId}' in pool '{poolId}' was not found in TrashTypes.");
            }

            return trashType;
        }
    }
}
