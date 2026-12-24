using System;

namespace GreenFactory.Domain
{
    public sealed class TrashRuntimeItem
    {
        public long ItemId { get; private set; }
        public long ParentBaleId { get; private set; }
        public string TrashId { get; private set; } = string.Empty;
        public TrashCategory Category { get; private set; }
        public TrashLifecycleState State { get; private set; }
        public TrashOwner Owner { get; private set; }
        public double Progress { get; private set; }
        public bool HadWrongDrop { get; private set; }
        public long LeaseId { get; private set; }

        public void Initialize(
            long itemId,
            long parentBaleId,
            string trashId,
            TrashCategory category,
            double spawnProgress,
            long leaseId = 0)
        {
            if (string.IsNullOrWhiteSpace(trashId))
            {
                throw new ArgumentException("TrashId cannot be null or whitespace.", nameof(trashId));
            }

            ItemId = itemId;
            ParentBaleId = parentBaleId;
            TrashId = trashId;
            Category = category;
            State = TrashLifecycleState.OnConveyor;
            Owner = TrashOwner.None;
            Progress = ClampProgress(spawnProgress);
            HadWrongDrop = false;
            LeaseId = leaseId;
        }

        public void ResetForPool()
        {
            ItemId = 0;
            ParentBaleId = 0;
            TrashId = string.Empty;
            Category = default;
            State = TrashLifecycleState.OnConveyor;
            Owner = TrashOwner.None;
            Progress = 0.0;
            HadWrongDrop = false;
            LeaseId = 0;
        }

        public bool TryClaim(TrashOwner owner)
        {
            if (owner == TrashOwner.None)
            {
                return false;
            }

            if (State != TrashLifecycleState.OnConveyor || Owner != TrashOwner.None)
            {
                return false;
            }

            Owner = owner;
            State = owner == TrashOwner.Player
                ? TrashLifecycleState.HeldByPlayer
                : TrashLifecycleState.TargetedByWorker;
            return true;
        }

        public void ReleaseToConveyor()
        {
            if (State == TrashLifecycleState.Stored || State == TrashLifecycleState.Fallen)
            {
                return;
            }

            Owner = TrashOwner.None;
            State = TrashLifecycleState.OnConveyor;
        }

        public void MarkWrongDrop()
        {
            if (State == TrashLifecycleState.Stored || State == TrashLifecycleState.Fallen)
            {
                return;
            }

            HadWrongDrop = true;
            ReleaseToConveyor();
        }

        public void AdvanceProgress(double deltaProgress)
        {
            if (State != TrashLifecycleState.OnConveyor)
            {
                return;
            }

            if (double.IsNaN(deltaProgress) || double.IsInfinity(deltaProgress))
            {
                throw new ArgumentOutOfRangeException(nameof(deltaProgress), "Delta progress must be finite.");
            }

            Progress = ClampProgress(Progress + deltaProgress);
        }

        public bool TryFinalizeStored()
        {
            if (State != TrashLifecycleState.HeldByPlayer && State != TrashLifecycleState.TargetedByWorker)
            {
                return false;
            }

            Owner = TrashOwner.None;
            State = TrashLifecycleState.Stored;
            return true;
        }

        public bool TryFinalizeFallen()
        {
            if (State != TrashLifecycleState.OnConveyor)
            {
                return false;
            }

            Owner = TrashOwner.None;
            State = TrashLifecycleState.Fallen;
            return true;
        }

        private static double ClampProgress(double value)
        {
            if (double.IsNaN(value) || value <= 0.0)
            {
                return 0.0;
            }

            return value >= 1.0 ? 1.0 : value;
        }
    }
}
