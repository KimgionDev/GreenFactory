using GreenFactory.Domain;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class BaleHealthTests
    {
        [Test]
        public void TryTap_TwoTapBale_TransitionsIntactToCrackedToBrokenAndRejectsThirdTap()
        {
            var bale = new BaleHealth(baleId: 101, maxTaps: 2);

            Assert.That(bale.State, Is.EqualTo(BaleState.Intact));
            Assert.That(bale.IsTerminal, Is.False);

            BaleTapResult firstTap = bale.TryTap();
            Assert.That(firstTap.Accepted, Is.True);
            Assert.That(firstTap.JustBroken, Is.False);
            Assert.That(firstTap.CurrentTaps, Is.EqualTo(1));
            Assert.That(firstTap.NewState, Is.EqualTo(BaleState.Cracked));
            Assert.That(firstTap.Reason, Is.EqualTo(BaleTapRejectReason.None));
            Assert.That(bale.IsTerminal, Is.False);

            BaleTapResult secondTap = bale.TryTap();
            Assert.That(secondTap.Accepted, Is.True);
            Assert.That(secondTap.JustBroken, Is.True);
            Assert.That(secondTap.CurrentTaps, Is.EqualTo(2));
            Assert.That(secondTap.NewState, Is.EqualTo(BaleState.Broken));
            Assert.That(secondTap.Reason, Is.EqualTo(BaleTapRejectReason.None));
            Assert.That(bale.IsTerminal, Is.True);

            BaleTapResult thirdTap = bale.TryTap();
            Assert.That(thirdTap.Accepted, Is.False);
            Assert.That(thirdTap.JustBroken, Is.False);
            Assert.That(thirdTap.CurrentTaps, Is.EqualTo(2));
            Assert.That(thirdTap.NewState, Is.EqualTo(BaleState.Broken));
            Assert.That(thirdTap.Reason, Is.EqualTo(BaleTapRejectReason.AlreadyBroken));
        }

        [Test]
        public void TryMarkFallenToPit_NonTerminalBale_SucceedsOnceAndBlocksFutureTaps()
        {
            var bale = new BaleHealth(baleId: 202, maxTaps: 2);

            Assert.That(bale.TryMarkFallenToPit(), Is.True);
            Assert.That(bale.State, Is.EqualTo(BaleState.FallenToPit));
            Assert.That(bale.IsTerminal, Is.True);

            Assert.That(bale.TryMarkFallenToPit(), Is.False);

            BaleTapResult tapAfterFall = bale.TryTap();
            Assert.That(tapAfterFall.Accepted, Is.False);
            Assert.That(tapAfterFall.JustBroken, Is.False);
            Assert.That(tapAfterFall.NewState, Is.EqualTo(BaleState.FallenToPit));
            Assert.That(tapAfterFall.Reason, Is.EqualTo(BaleTapRejectReason.AlreadyFallen));
        }

        [Test]
        public void Reset_AfterBrokenOrFallen_RestoresIntactStateForPoolReuse()
        {
            var bale = new BaleHealth(baleId: 1, maxTaps: 2);
            bale.TryTap();
            bale.TryTap();
            Assert.That(bale.IsTerminal, Is.True);

            bale.Reset(baleId: 99, maxTaps: 3);

            Assert.That(bale.BaleId, Is.EqualTo(99));
            Assert.That(bale.MaxTaps, Is.EqualTo(3));
            Assert.That(bale.CurrentTaps, Is.EqualTo(0));
            Assert.That(bale.State, Is.EqualTo(BaleState.Intact));
            Assert.That(bale.IsTerminal, Is.False);

            BaleTapResult tap = bale.TryTap();
            Assert.That(tap.Accepted, Is.True);
            Assert.That(tap.NewState, Is.EqualTo(BaleState.Cracked));
        }
    }
}
