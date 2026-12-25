using GreenFactory.Domain;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class ConveyorSessionTests
    {
        private static LevelConfigData CreateLevelConfig(
            int initialGold = 100,
            int initialScore = 50,
            int organicCapacity = 5,
            int recyclableCapacity = 5,
            int hazardousCapacity = 5)
        {
            return new LevelConfigData(
                levelId: "level_cai_rang",
                displayName: "Cai Rang",
                configVersion: "cai_rang_v3_3",
                initialGold: initialGold,
                bossTargetGold: 500,
                initialScore: initialScore,
                organicCapacity: organicCapacity,
                recyclableCapacity: recyclableCapacity,
                hazardousCapacity: hazardousCapacity,
                initialBlockSlots: 3,
                waveId: "wave_1",
                bossId: "boss_1",
                orderBoardId: "board_1");
        }

        private static ScoringConfigData CreateScoringConfig()
        {
            return new ScoringConfigData(
                levelId: "level_cai_rang",
                wrongDropGoldPenalty: 2,
                wrongDropScorePenalty: 10,
                pitItemGoldPenalty: 3,
                pitItemScorePenalty: 15,
                unopenedBaleGoldPenalty: 18,
                unopenedBaleScorePenalty: 90,
                oneStarMinScore: 100,
                twoStarMinScore: 200,
                threeStarMinScore: 300);
        }

        private static GameplayRulesData CreateRules() => new GameplayRulesData(binWarningRatio: 0.8f);

        private static TrashRuntimeItem CreateHeldItem(long id, TrashCategory category)
        {
            var item = new TrashRuntimeItem();
            item.Initialize(id, 1, $"trash_{id}", category, 0.3);
            item.TryClaim(TrashOwner.Player);
            return item;
        }

        [Test]
        public void TryDropIntoBin_CorrectCategoryWithSpace_StoresWithoutGoldReward()
        {
            var session = new ConveyorSessionState(CreateLevelConfig(), CreateScoringConfig(), CreateRules());
            TrashRuntimeItem item = CreateHeldItem(1, TrashCategory.Organic);

            BinProcessResult result = session.TryDropIntoBin(item, TrashCategory.Organic);

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.Outcome, Is.EqualTo(BinDropOutcome.Stored));
            Assert.That(result.GoldDelta, Is.EqualTo(0));
            Assert.That(result.ScoreDelta, Is.EqualTo(0));
            Assert.That(session.Gold, Is.EqualTo(100));
            Assert.That(session.Score, Is.EqualTo(50));
            Assert.That(session.GetBinCount(TrashCategory.Organic), Is.EqualTo(1));
            Assert.That(item.State, Is.EqualTo(TrashLifecycleState.Stored));
        }

        [Test]
        public void TryDropIntoBin_WrongCategory_AppliesPenaltyAndMarksWrongDrop()
        {
            var session = new ConveyorSessionState(CreateLevelConfig(), CreateScoringConfig(), CreateRules());
            TrashRuntimeItem item = CreateHeldItem(2, TrashCategory.Hazardous);

            BinProcessResult result = session.TryDropIntoBin(item, TrashCategory.Organic);

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Outcome, Is.EqualTo(BinDropOutcome.WrongCategory));
            Assert.That(result.GoldDelta, Is.EqualTo(-2));
            Assert.That(result.ScoreDelta, Is.EqualTo(-10));
            Assert.That(session.Gold, Is.EqualTo(98));
            Assert.That(session.Score, Is.EqualTo(40));
            Assert.That(item.HadWrongDrop, Is.True);
            Assert.That(item.State, Is.EqualTo(TrashLifecycleState.OnConveyor));
        }

        [Test]
        public void TryDropIntoBin_FullBin_AppliesZeroPenaltyAndReturnsToConveyor()
        {
            var session = new ConveyorSessionState(
                CreateLevelConfig(organicCapacity: 1),
                CreateScoringConfig(),
                CreateRules());

            TrashRuntimeItem first = CreateHeldItem(1, TrashCategory.Organic);
            Assert.That(session.TryDropIntoBin(first, TrashCategory.Organic).Accepted, Is.True);
            Assert.That(session.IsBinFull(TrashCategory.Organic), Is.True);

            TrashRuntimeItem second = CreateHeldItem(2, TrashCategory.Organic);
            BinProcessResult result = session.TryDropIntoBin(second, TrashCategory.Organic);

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Outcome, Is.EqualTo(BinDropOutcome.BinFull));
            Assert.That(result.GoldDelta, Is.EqualTo(0));
            Assert.That(result.ScoreDelta, Is.EqualTo(0));
            Assert.That(session.Gold, Is.EqualTo(100));
            Assert.That(second.State, Is.EqualTo(TrashLifecycleState.OnConveyor));
            Assert.That(second.HadWrongDrop, Is.False);
        }

        [Test]
        public void ApplyPitPenalties_TrashAndBale_ApplyOnceOnlyAndFloorScoreAtZero()
        {
            var session = new ConveyorSessionState(
                CreateLevelConfig(initialGold: 15, initialScore: 20),
                CreateScoringConfig(),
                CreateRules());

            var trash = new TrashRuntimeItem();
            trash.Initialize(10, 1, "leaf", TrashCategory.Organic, 0.9);

            Assert.That(session.ApplyTrashPitPenalty(trash), Is.True);
            Assert.That(session.ApplyTrashPitPenalty(trash), Is.False);
            Assert.That(session.Gold, Is.EqualTo(12));
            Assert.That(session.Score, Is.EqualTo(5));

            bool bankruptTriggered = false;
            session.OnBankrupt += () => bankruptTriggered = true;

            var bale = new BaleHealth(baleId: 50, maxTaps: 2);
            Assert.That(session.ApplyBalePitPenalty(bale), Is.True);
            Assert.That(session.ApplyBalePitPenalty(bale), Is.False);
            Assert.That(session.Gold, Is.EqualTo(-6));
            Assert.That(session.Score, Is.EqualTo(0));
            Assert.That(session.IsBankrupt, Is.True);
            Assert.That(bankruptTriggered, Is.True);
        }

        [Test]
        public void BinWarningAndFullThresholds_EightyAndHundredPercent_ReportAccurately()
        {
            var session = new ConveyorSessionState(
                CreateLevelConfig(recyclableCapacity: 5),
                CreateScoringConfig(),
                CreateRules());

            for (int i = 1; i <= 3; i++)
            {
                session.TryDropIntoBin(CreateHeldItem(i, TrashCategory.Recyclable), TrashCategory.Recyclable);
            }

            Assert.That(session.IsBinWarning(TrashCategory.Recyclable), Is.False);
            Assert.That(session.IsBinFull(TrashCategory.Recyclable), Is.False);

            session.TryDropIntoBin(CreateHeldItem(4, TrashCategory.Recyclable), TrashCategory.Recyclable);
            Assert.That(session.IsBinWarning(TrashCategory.Recyclable), Is.True);
            Assert.That(session.IsBinFull(TrashCategory.Recyclable), Is.False);

            session.TryDropIntoBin(CreateHeldItem(5, TrashCategory.Recyclable), TrashCategory.Recyclable);
            Assert.That(session.IsBinWarning(TrashCategory.Recyclable), Is.True);
            Assert.That(session.IsBinFull(TrashCategory.Recyclable), Is.True);
        }

        [Test]
        public void TryDropIntoBin_WrongCategoryIntoFullBin_AppliesWrongCategoryPenalty()
        {
            var session = new ConveyorSessionState(
                CreateLevelConfig(organicCapacity: 1),
                CreateScoringConfig(),
                CreateRules());

            session.TryDropIntoBin(CreateHeldItem(1, TrashCategory.Organic), TrashCategory.Organic);
            Assert.That(session.IsBinFull(TrashCategory.Organic), Is.True);

            TrashRuntimeItem wrongItem = CreateHeldItem(2, TrashCategory.Hazardous);
            BinProcessResult result = session.TryDropIntoBin(wrongItem, TrashCategory.Organic);

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Outcome, Is.EqualTo(BinDropOutcome.WrongCategory));
            Assert.That(result.GoldDelta, Is.EqualTo(-2));
            Assert.That(result.ScoreDelta, Is.EqualTo(-10));
            Assert.That(session.Gold, Is.EqualTo(98));
            Assert.That(session.Score, Is.EqualTo(40));
            Assert.That(wrongItem.HadWrongDrop, Is.True);
            Assert.That(wrongItem.State, Is.EqualTo(TrashLifecycleState.OnConveyor));
        }
    }
}
