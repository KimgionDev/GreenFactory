using GreenFactory.Domain;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class WaveStateMachineTests
    {
        private static WaveConfigData CreateDefaultWaveConfig()
        {
            return new WaveConfigData(
                waveId: "wave_1",
                balesPerBurst: 4,
                burstDurationSeconds: 8.0,
                restSeconds: 16.0,
                trashPerBale: 6,
                baleTapCount: 2,
                baleLifetimeSeconds: 15.0,
                trashLifetimeSeconds: 17.5,
                trashPoolId: "pool_default",
                repeatForever: true);
        }

        private static GameplayRulesData CreateDefaultRules()
        {
            return new GameplayRulesData(
                configVersion: "cai_rang_v3_3",
                binWarningRatio: 0.8f,
                maxTrashSpawnProgress: 0.7f,
                bossCountdownSeconds: 3f,
                orderFreeRefreshEveryBursts: 3,
                restWarningSeconds: 3f,
                touchDragOffsetY: -50f);
        }

        [Test]
        public void Tick_NormalBurstFourBales_SpawnsAtIntervalsThenDrainsUntilEmptyAndStartsRest()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalBurst));
            Assert.That(machine.BurstIndex, Is.EqualTo(1));
            Assert.That(machine.BaseSpawnIntervalSeconds, Is.EqualTo(2.0).Within(1e-6));

            WaveTickResult t0 = machine.Tick(0.0, activeBaleCount: 0, activeTrashCount: 0);
            Assert.That(t0.BalesToSpawn, Is.EqualTo(1));
            Assert.That(t0.EnteredDrain, Is.False);
            Assert.That(t0.CurrentPhase, Is.EqualTo(WavePhase.NormalBurst));

            WaveTickResult t1 = machine.Tick(2.0, activeBaleCount: 1, activeTrashCount: 0);
            Assert.That(t1.BalesToSpawn, Is.EqualTo(1));
            Assert.That(t1.EnteredDrain, Is.False);

            WaveTickResult t2 = machine.Tick(2.0, activeBaleCount: 2, activeTrashCount: 0);
            Assert.That(t2.BalesToSpawn, Is.EqualTo(1));
            Assert.That(t2.EnteredDrain, Is.False);

            WaveTickResult t3 = machine.Tick(2.0, activeBaleCount: 3, activeTrashCount: 0);
            Assert.That(t3.BalesToSpawn, Is.EqualTo(1));
            Assert.That(t3.EnteredDrain, Is.True);
            Assert.That(t3.CurrentPhase, Is.EqualTo(WavePhase.Drain));

            WaveTickResult drainWithBales = machine.Tick(1.0, activeBaleCount: 1, activeTrashCount: 0);
            Assert.That(drainWithBales.RestStarted, Is.False);
            Assert.That(drainWithBales.CurrentPhase, Is.EqualTo(WavePhase.Drain));

            WaveTickResult drainWithTrash = machine.Tick(1.0, activeBaleCount: 0, activeTrashCount: 2);
            Assert.That(drainWithTrash.RestStarted, Is.False);
            Assert.That(drainWithTrash.CurrentPhase, Is.EqualTo(WavePhase.Drain));

            WaveTickResult drainEmpty = machine.Tick(0.5, activeBaleCount: 0, activeTrashCount: 0);
            Assert.That(drainEmpty.RestStarted, Is.True);
            Assert.That(drainEmpty.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(16.0).Within(1e-6));
        }

        [Test]
        public void SetConveyorSpeedMultiplier_SlowdownMultipliers_ScalesEffectiveSpawnInterval()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            Assert.That(machine.EffectiveSpawnIntervalSeconds, Is.EqualTo(2.0).Within(1e-6));

            machine.SetConveyorSpeedMultiplier(0.90);
            Assert.That(machine.EffectiveSpawnIntervalSeconds, Is.EqualTo(2.0 / 0.90).Within(1e-6));

            machine.SetConveyorSpeedMultiplier(0.80);
            Assert.That(machine.EffectiveSpawnIntervalSeconds, Is.EqualTo(2.5).Within(1e-6));
        }

        [Test]
        public void Tick_NormalRestWarningAndExpiry_TriggersWarningOnceAndAutoClosesPanels()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            machine.Tick(0.0, 0, 0);
            machine.Tick(2.0, 1, 0);
            machine.Tick(2.0, 2, 0);
            machine.Tick(2.0, 3, 0);
            machine.Tick(0.5, 0, 0);

            Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));

            WaveTickResult beforeWarning = machine.Tick(12.0, 0, 0);
            Assert.That(beforeWarning.RestWarningEntered, Is.False);
            Assert.That(machine.IsRestWarningActive, Is.False);
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(4.0).Within(1e-6));

            WaveTickResult enterWarning = machine.Tick(1.0, 0, 0);
            Assert.That(enterWarning.RestWarningEntered, Is.True);
            Assert.That(machine.IsRestWarningActive, Is.True);
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(3.0).Within(1e-6));

            WaveTickResult stillInWarning = machine.Tick(1.0, 0, 0);
            Assert.That(stillInWarning.RestWarningEntered, Is.False);
            Assert.That(stillInWarning.RestEnded, Is.False);
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(2.0).Within(1e-6));

            WaveTickResult restExpired = machine.Tick(2.0, 0, 0);
            Assert.That(restExpired.RestEnded, Is.True);
            Assert.That(restExpired.RestWasSkipped, Is.False);
            Assert.That(restExpired.AutoClosePanelsRequested, Is.True);
            Assert.That(restExpired.BurstStarted, Is.True);
            Assert.That(restExpired.BurstIndex, Is.EqualTo(2));
            Assert.That(restExpired.CurrentPhase, Is.EqualTo(WavePhase.NormalBurst));
        }

        [Test]
        public void SkipRest_DuringNormalRest_EndsRestAndRequestsAutoClosePanels()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            machine.Tick(6.0, 0, 0);
            machine.Tick(0.5, 0, 0);
            Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));

            WaveTickResult skipped = machine.SkipRest();
            Assert.That(skipped.RestEnded, Is.True);
            Assert.That(skipped.RestWasSkipped, Is.True);
            Assert.That(skipped.AutoClosePanelsRequested, Is.True);
            Assert.That(skipped.BurstStarted, Is.True);
            Assert.That(skipped.BurstIndex, Is.EqualTo(2));
            Assert.That(skipped.CurrentPhase, Is.EqualTo(WavePhase.NormalBurst));
        }

        [Test]
        public void CalculateRemainingTrashLifetimeSeconds_ClampedProgress_MeetsMinimumLifetimesAcrossSpeeds()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            double clamped = machine.ClampTrashSpawnProgress(0.95);
            Assert.That(clamped, Is.EqualTo(0.70).Within(1e-6));

            machine.SetConveyorSpeedMultiplier(1.0);
            Assert.That(machine.CalculateRemainingTrashLifetimeSeconds(0.95), Is.GreaterThanOrEqualTo(5.25));

            machine.SetConveyorSpeedMultiplier(0.90);
            Assert.That(machine.CalculateRemainingTrashLifetimeSeconds(0.95), Is.EqualTo(5.833333).Within(1e-4));

            machine.SetConveyorSpeedMultiplier(0.80);
            Assert.That(machine.CalculateRemainingTrashLifetimeSeconds(0.95), Is.EqualTo(6.5625).Within(1e-4));
        }

        [Test]
        public void PauseAndResume_DuringNormalRest_FreezesTimersAndRestoresExactPhase()
        {
            var machine = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            machine.Tick(6.0, 0, 0);
            machine.Tick(0.5, 0, 0);
            Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));

            machine.Tick(4.0, 0, 0);
            double remainingBeforePause = machine.RemainingRestSeconds;
            Assert.That(remainingBeforePause, Is.EqualTo(12.0).Within(1e-6));

            machine.Pause();
            Assert.That(machine.IsPaused, Is.True);
            Assert.That(machine.PausedFromPhase, Is.EqualTo(WavePhase.NormalRest));

            WaveTickResult pausedTick = machine.Tick(10.0, 0, 0);
            Assert.That(pausedTick.BalesToSpawn, Is.EqualTo(0));
            Assert.That(pausedTick.CurrentPhase, Is.EqualTo(WavePhase.Paused));
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(remainingBeforePause).Within(1e-6));

            machine.Resume();
            Assert.That(machine.IsPaused, Is.False);
            Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));
            Assert.That(machine.RemainingRestSeconds, Is.EqualTo(remainingBeforePause).Within(1e-6));
        }

        [Test]
        public void Tick_RestExpiryWithOvershoot_CarriesOverSpawnProgressIntoNextBurst()
        {
            var machineA = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());
            var machineB = new WaveStateMachine(CreateDefaultWaveConfig(), CreateDefaultRules());

            // Advance both machines to 1.0s remaining in NormalRest (16s rest -> 15s elapsed)
            foreach (WaveStateMachine machine in new[] { machineA, machineB })
            {
                machine.Tick(6.0, 0, 0);
                machine.Tick(0.5, 0, 0);
                machine.Tick(15.0, 0, 0);
                Assert.That(machine.CurrentPhase, Is.EqualTo(WavePhase.NormalRest));
                Assert.That(machine.RemainingRestSeconds, Is.EqualTo(1.0).Within(1e-6));
            }

            // Machine A: exact boundary Tick(1.0) then Tick(2.0) -> 1st bale at rest end + 2nd bale after 2.0s = 2 bales
            WaveTickResult a1 = machineA.Tick(1.0, 0, 0);
            Assert.That(a1.RestEnded, Is.True);
            Assert.That(a1.BurstStarted, Is.True);
            WaveTickResult a2 = machineA.Tick(2.0, 0, 0);
            Assert.That(a2.BalesToSpawn, Is.EqualTo(2));

            // Machine B: single overshoot Tick(3.0) then Tick(0.0) -> carries 2.0s overshoot into next burst -> 2 bales
            WaveTickResult b1 = machineB.Tick(3.0, 0, 0);
            Assert.That(b1.RestEnded, Is.True);
            Assert.That(b1.BurstStarted, Is.True);
            WaveTickResult b2 = machineB.Tick(0.0, 0, 0);
            Assert.That(b2.BalesToSpawn, Is.EqualTo(2));
        }
    }
}
