using GreenFactory.Application;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class SimulationClockTests
    {
        [Test]
        public void Advance_UnpausedAndPaused_TracksMonotonicTimeAndFreezesWhilePaused()
        {
            var clock = new SimulationClock();

            Assert.That(clock.ElapsedMs, Is.EqualTo(0));
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(0.0).Within(1e-9));
            Assert.That(clock.IsPaused, Is.False);

            clock.Advance(1.25);
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(1.25).Within(1e-9));
            Assert.That(clock.ElapsedMs, Is.EqualTo(1250));

            clock.SetPaused(true);
            Assert.That(clock.IsPaused, Is.True);

            clock.Advance(5.0);
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(1.25).Within(1e-9));
            Assert.That(clock.ElapsedMs, Is.EqualTo(1250));

            clock.SetPaused(false);
            clock.Advance(0.5);
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(1.75).Within(1e-9));
            Assert.That(clock.ElapsedMs, Is.EqualTo(1750));
        }

        [Test]
        public void RestoreElapsedMs_SavedValue_RestoresExactSecondsAndMilliseconds()
        {
            var clock = new SimulationClock();
            clock.Advance(2.0);

            clock.RestoreElapsedMs(15750);

            Assert.That(clock.ElapsedMs, Is.EqualTo(15750));
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(15.75).Within(1e-9));
        }

        [Test]
        public void RestoreElapsedMs_LargeExactMillisecondValue_PreservesExactMillisecondsAndSeconds()
        {
            var clock = new SimulationClock();

            clock.RestoreElapsedMs(32768001);

            Assert.That(clock.ElapsedMs, Is.EqualTo(32768001));
            Assert.That(clock.ElapsedSeconds, Is.EqualTo(32768.001).Within(1e-9));
        }
    }
}
