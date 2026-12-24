using GreenFactory.Components;
using GreenFactory.Domain;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class TrashOwnershipAndPoolTests
    {
        private static TrashTypeData CreateSampleTrashType()
        {
            return new TrashTypeData("plastic_bottle", "Plastic Bottle", TrashCategory.Recyclable, 10, 0, 16, 8);
        }

        [Test]
        public void TryClaim_PlayerAndWorkerContention_AllowsSingleOwnerAndPreservesProgressOnRelease()
        {
            var item = new TrashRuntimeItem();
            item.Initialize(itemId: 1, parentBaleId: 10, trashId: "plastic_bottle", TrashCategory.Recyclable, spawnProgress: 0.25);

            item.AdvanceProgress(0.15);
            Assert.That(item.Progress, Is.EqualTo(0.40).Within(1e-6));

            Assert.That(item.TryClaim(TrashOwner.Player), Is.True);
            Assert.That(item.State, Is.EqualTo(TrashLifecycleState.HeldByPlayer));
            Assert.That(item.Owner, Is.EqualTo(TrashOwner.Player));

            Assert.That(item.TryClaim(TrashOwner.Worker), Is.False);
            Assert.That(item.Owner, Is.EqualTo(TrashOwner.Player));

            item.AdvanceProgress(0.20);
            Assert.That(item.Progress, Is.EqualTo(0.40).Within(1e-6));

            item.ReleaseToConveyor();
            Assert.That(item.State, Is.EqualTo(TrashLifecycleState.OnConveyor));
            Assert.That(item.Owner, Is.EqualTo(TrashOwner.None));
            Assert.That(item.Progress, Is.EqualTo(0.40).Within(1e-6));

            Assert.That(item.TryClaim(TrashOwner.Worker), Is.True);
            Assert.That(item.State, Is.EqualTo(TrashLifecycleState.TargetedByWorker));
            Assert.That(item.TryClaim(TrashOwner.Player), Is.False);
        }

        [Test]
        public void TryFinalize_StoredAndFallen_SucceedOnceOnly()
        {
            var storedItem = new TrashRuntimeItem();
            storedItem.Initialize(1, 1, "plastic_bottle", TrashCategory.Recyclable, 0.2);

            Assert.That(storedItem.TryFinalizeStored(), Is.False);
            Assert.That(storedItem.State, Is.EqualTo(TrashLifecycleState.OnConveyor));

            Assert.That(storedItem.TryClaim(TrashOwner.Player), Is.True);
            Assert.That(storedItem.TryFinalizeStored(), Is.True);
            Assert.That(storedItem.State, Is.EqualTo(TrashLifecycleState.Stored));
            Assert.That(storedItem.TryFinalizeStored(), Is.False);
            Assert.That(storedItem.TryFinalizeFallen(), Is.False);

            storedItem.MarkWrongDrop();
            Assert.That(storedItem.State, Is.EqualTo(TrashLifecycleState.Stored));
            Assert.That(storedItem.HadWrongDrop, Is.False);

            var heldItem = new TrashRuntimeItem();
            heldItem.Initialize(2, 1, "plastic_bottle", TrashCategory.Recyclable, 0.2);
            Assert.That(heldItem.TryClaim(TrashOwner.Player), Is.True);
            Assert.That(heldItem.TryFinalizeFallen(), Is.False);

            var targetedItem = new TrashRuntimeItem();
            targetedItem.Initialize(3, 1, "plastic_bottle", TrashCategory.Recyclable, 0.2);
            Assert.That(targetedItem.TryClaim(TrashOwner.Worker), Is.True);
            Assert.That(targetedItem.TryFinalizeFallen(), Is.False);

            var fallenItem = new TrashRuntimeItem();
            fallenItem.Initialize(4, 1, "plastic_bottle", TrashCategory.Recyclable, 0.2);

            Assert.That(fallenItem.TryFinalizeFallen(), Is.True);
            Assert.That(fallenItem.State, Is.EqualTo(TrashLifecycleState.Fallen));
            Assert.That(fallenItem.TryFinalizeFallen(), Is.False);
            Assert.That(fallenItem.TryFinalizeStored(), Is.False);

            fallenItem.MarkWrongDrop();
            Assert.That(fallenItem.State, Is.EqualTo(TrashLifecycleState.Fallen));
            Assert.That(fallenItem.HadWrongDrop, Is.False);
        }

        [Test]
        public void TrashPool_RentReleaseAndReuse_GeneratesNewIdsIsIdempotentAndInvalidatesStaleLeases()
        {
            int onBeforeReturnCount = 0;
            var pool = new TrashPool(_ => onBeforeReturnCount++);
            TrashTypeData trashType = CreateSampleTrashType();

            PooledTrashRecord first = pool.Rent(parentBaleId: 5, trashType, spawnProgress: 0.3, sprite: null);
            long firstItemId = first.Item.ItemId;
            long firstLeaseId = first.LeaseId;

            Assert.That(pool.ActiveCount, Is.EqualTo(1));
            Assert.That(pool.IsLeaseValid(first, firstLeaseId), Is.True);

            pool.Release(first);
            pool.Release(first);

            Assert.That(onBeforeReturnCount, Is.EqualTo(1));
            Assert.That(first.Item.ItemId, Is.EqualTo(0));
            Assert.That(first.LeaseId, Is.EqualTo(0));
            Assert.That(pool.ActiveCount, Is.EqualTo(0));
            Assert.That(pool.AvailableCount, Is.EqualTo(1));
            Assert.That(pool.IsLeaseValid(first, firstLeaseId), Is.False);

            PooledTrashRecord reused = pool.Rent(parentBaleId: 6, trashType, spawnProgress: 0.5, sprite: null);
            Assert.That(reused, Is.SameAs(first));
            Assert.That(reused.Item.ItemId, Is.GreaterThan(firstItemId));
            Assert.That(reused.LeaseId, Is.GreaterThan(firstLeaseId));
            Assert.That(pool.IsLeaseValid(reused, firstLeaseId), Is.False);
            Assert.That(pool.IsLeaseValid(reused, reused.LeaseId), Is.True);
        }

        [Test]
        public void BalePool_RentReleaseAndReuse_GeneratesNewIdsIsIdempotentAndInvalidatesStaleLeases()
        {
            int onBeforeReturnCount = 0;
            var pool = new BalePool(_ => onBeforeReturnCount++);

            BaleHealth first = pool.Rent(maxTaps: 2, out long firstLeaseId);
            long firstBaleId = first.BaleId;
            first.TryTap();

            Assert.That(pool.ActiveCount, Is.EqualTo(1));
            Assert.That(pool.IsLeaseValid(first, firstLeaseId), Is.True);

            pool.Release(first);
            pool.Release(first);

            Assert.That(onBeforeReturnCount, Is.EqualTo(1));
            Assert.That(first.BaleId, Is.EqualTo(0));
            Assert.That(first.State, Is.EqualTo(BaleState.Intact));
            Assert.That(pool.ActiveCount, Is.EqualTo(0));
            Assert.That(pool.AvailableCount, Is.EqualTo(1));
            Assert.That(pool.IsLeaseValid(first, firstLeaseId), Is.False);

            BaleHealth reused = pool.Rent(maxTaps: 3, out long secondLeaseId);
            Assert.That(reused, Is.SameAs(first));
            Assert.That(reused.BaleId, Is.GreaterThan(firstBaleId));
            Assert.That(reused.MaxTaps, Is.EqualTo(3));
            Assert.That(reused.CurrentTaps, Is.EqualTo(0));
            Assert.That(reused.State, Is.EqualTo(BaleState.Intact));
            Assert.That(secondLeaseId, Is.GreaterThan(firstLeaseId));
            Assert.That(pool.IsLeaseValid(reused, firstLeaseId), Is.False);
            Assert.That(pool.IsLeaseValid(reused, secondLeaseId), Is.True);
        }
    }
}
