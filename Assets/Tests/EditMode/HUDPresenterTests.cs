using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Domain;
using GreenFactory.Presentation;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class HUDPresenterTests
    {
        private sealed class StubGameConfigProvider : IGameConfigProvider
        {
            private readonly GameConfigSnapshot _snapshot;

            public StubGameConfigProvider(GameConfigSnapshot snapshot)
            {
                _snapshot = snapshot;
            }

            public Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default)
            {
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(_snapshot);
            }
        }

        private sealed class MockHUDView : IHUDView
        {
            public int Gold { get; private set; }
            public int GoldUpdateCount { get; private set; }
            public int Score { get; private set; }
            public int BurstIndex { get; private set; }
            public string PhaseText { get; private set; }
            public double RemainingRestSeconds { get; private set; }
            public bool RestVisible { get; private set; }
            public bool RestWarning { get; private set; }
            public bool SkipRestVisible { get; private set; }
            public bool PausedOverlay { get; private set; }
            public Dictionary<TrashCategory, (int current, int capacity, bool warning, bool full)> Bins { get; } =
                new Dictionary<TrashCategory, (int, int, bool, bool)>();

            public event Action OnSkipRestClicked;
            public event Action OnPauseClicked;
            public event Action OnResumeClicked;

            public void TriggerSkipRest() => OnSkipRestClicked?.Invoke();
            public void TriggerPause() => OnPauseClicked?.Invoke();
            public void TriggerResume() => OnResumeClicked?.Invoke();

            public void SetGold(int gold)
            {
                Gold = gold;
                GoldUpdateCount++;
            }

            public void SetScore(int score) => Score = score;
            public void SetBurstIndex(int burstIndex) => BurstIndex = burstIndex;
            public void SetPhaseText(string phaseText) => PhaseText = phaseText;

            public void SetRestCountdown(double remainingSeconds, bool visible, bool isWarning)
            {
                RemainingRestSeconds = remainingSeconds;
                RestVisible = visible;
                RestWarning = isWarning;
            }

            public void SetSkipRestVisible(bool visible) => SkipRestVisible = visible;

            public void SetBinCapacity(TrashCategory category, int current, int capacity, bool isWarning, bool isFull)
            {
                Bins[category] = (current, capacity, isWarning, isFull);
            }

            public void SetPausedOverlay(bool isPaused) => PausedOverlay = isPaused;
        }

        private static ConveyorSessionState CreateSession(out GameConfigSnapshot snapshot)
        {
            var level = new LevelConfigData("level_cai_rang", "Cai Rang", "cai_rang_v3_3", 120, 500, 30, 5, 5, 5, 3, "w1", "b1", "o1");
            var scoring = new ScoringConfigData("level_cai_rang", 2, 10, 3, 15, 18, 90, 100, 200, 300);
            var rules = new GameplayRulesData();
            snapshot = new GameConfigSnapshot("cai_rang_v3_3", new[] { level }, null, null, null, null, null, null, null, null, null, null, new[] { scoring }, rules);
            return new ConveyorSessionState(level, scoring, rules);
        }

        [Test]
        public async Task InitializeAsync_WithStubConfigProvider_PopulatesViewAndTracksEvents()
        {
            ConveyorSessionState session = CreateSession(out GameConfigSnapshot snapshot);
            var view = new MockHUDView();
            bool skipCalled = false;
            bool pauseCalled = false;

            using var presenter = new HUDPresenter(
                view,
                new StubGameConfigProvider(snapshot),
                session,
                onSkipRestRequested: () => skipCalled = true,
                onPauseToggleRequested: () => pauseCalled = true);

            await presenter.InitializeAsync();

            Assert.That(presenter.LoadedConfig, Is.SameAs(snapshot));
            Assert.That(view.Gold, Is.EqualTo(120));
            Assert.That(view.Score, Is.EqualTo(30));
            Assert.That(view.Bins[TrashCategory.Organic], Is.EqualTo((0, 5, false, false)));

            var item = new TrashRuntimeItem();
            item.Initialize(1, 1, "leaf", TrashCategory.Organic, 0.2);
            item.TryClaim(TrashOwner.Player);
            session.TryDropIntoBin(item, TrashCategory.Organic);
            Assert.That(view.Bins[TrashCategory.Organic], Is.EqualTo((1, 5, false, false)));

            var wrongItem = new TrashRuntimeItem();
            wrongItem.Initialize(2, 1, "leaf", TrashCategory.Organic, 0.2);
            wrongItem.TryClaim(TrashOwner.Player);
            session.TryDropIntoBin(wrongItem, TrashCategory.Hazardous);
            Assert.That(view.Gold, Is.EqualTo(118));
            Assert.That(view.Score, Is.EqualTo(20));

            presenter.UpdateWaveState(WavePhase.NormalRest, burstIndex: 2, remainingRestSeconds: 2.5, isRestWarning: true);
            Assert.That(view.BurstIndex, Is.EqualTo(2));
            Assert.That(view.RestVisible, Is.True);
            Assert.That(view.RestWarning, Is.True);
            Assert.That(view.SkipRestVisible, Is.True);

            presenter.UpdatePausedState(true);
            Assert.That(view.PausedOverlay, Is.True);

            view.TriggerSkipRest();
            view.TriggerPause();
            Assert.That(skipCalled, Is.True);
            Assert.That(pauseCalled, Is.True);
        }

        [Test]
        public async Task Dispose_AfterInitialization_UnsubscribesSymmetricallyWithoutDuplicateUpdates()
        {
            ConveyorSessionState session = CreateSession(out GameConfigSnapshot snapshot);
            var view = new MockHUDView();

            var presenter = new HUDPresenter(view, new StubGameConfigProvider(snapshot), session);
            await presenter.InitializeAsync();
            int updatesBeforeDispose = view.GoldUpdateCount;

            presenter.Dispose();

            var item = new TrashRuntimeItem();
            item.Initialize(1, 1, "leaf", TrashCategory.Organic, 0.8);
            session.ApplyTrashPitPenalty(item);

            Assert.That(session.Gold, Is.EqualTo(117));
            Assert.That(view.GoldUpdateCount, Is.EqualTo(updatesBeforeDispose));
            Assert.That(view.Gold, Is.EqualTo(120));
        }
    }
}
