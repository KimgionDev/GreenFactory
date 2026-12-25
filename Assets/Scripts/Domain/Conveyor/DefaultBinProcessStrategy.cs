using System;

namespace GreenFactory.Domain
{
    public sealed class DefaultBinProcessStrategy : IBinProcessStrategy
    {
        public BinProcessResult ProcessDrop(
            TrashRuntimeItem item,
            TrashCategory targetCategory,
            int currentBinCount,
            int binCapacity,
            ScoringConfigData scoringConfig)
        {
            if (scoringConfig == null)
            {
                throw new ArgumentNullException(nameof(scoringConfig));
            }

            if (item == null ||
                (item.State != TrashLifecycleState.HeldByPlayer &&
                 item.State != TrashLifecycleState.TargetedByWorker))
            {
                return new BinProcessResult(
                    accepted: false,
                    outcome: BinDropOutcome.InvalidState,
                    reason: "Item is not currently held or targeted.",
                    goldDelta: 0,
                    scoreDelta: 0,
                    category: targetCategory,
                    newBinCount: currentBinCount,
                    binCapacity: binCapacity);
            }

            if (item.Category != targetCategory)
            {
                item.MarkWrongDrop();
                return new BinProcessResult(
                    accepted: false,
                    outcome: BinDropOutcome.WrongCategory,
                    reason: "Item category does not match target bin.",
                    goldDelta: -scoringConfig.WrongDropGoldPenalty,
                    scoreDelta: -scoringConfig.WrongDropScorePenalty,
                    category: targetCategory,
                    newBinCount: currentBinCount,
                    binCapacity: binCapacity);
            }

            if (currentBinCount >= binCapacity)
            {
                item.ReleaseToConveyor();
                return new BinProcessResult(
                    accepted: false,
                    outcome: BinDropOutcome.BinFull,
                    reason: "Target bin is full.",
                    goldDelta: 0,
                    scoreDelta: 0,
                    category: targetCategory,
                    newBinCount: currentBinCount,
                    binCapacity: binCapacity);
            }

            if (!item.TryFinalizeStored())
            {
                return new BinProcessResult(
                    accepted: false,
                    outcome: BinDropOutcome.InvalidState,
                    reason: "Item could not be finalized as stored.",
                    goldDelta: 0,
                    scoreDelta: 0,
                    category: targetCategory,
                    newBinCount: currentBinCount,
                    binCapacity: binCapacity);
            }

            return new BinProcessResult(
                accepted: true,
                outcome: BinDropOutcome.Stored,
                reason: "Stored",
                goldDelta: 0,
                scoreDelta: 0,
                category: targetCategory,
                newBinCount: currentBinCount + 1,
                binCapacity: binCapacity);
        }
    }
}
