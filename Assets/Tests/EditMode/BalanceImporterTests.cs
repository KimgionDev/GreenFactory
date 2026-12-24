using System.Linq;
using GreenFactory.Configuration;
using GreenFactory.Domain;
using GreenFactory.Editor.BalanceImporter;
using NUnit.Framework;
using UnityEngine;

namespace GreenFactory.Tests.EditMode
{
    public sealed class BalanceImporterTests
    {
        [Test]
        public void ImportAndValidate_FileChuanCaiRang_HopLeVaDungThongSo()
        {
            BalanceImportResult result = BalanceImporter.ImportAndValidate(BalanceImporter.DefaultBalancePath);

            Assert.That(result.IsSuccess, Is.True, string.Join("\n", result.Validation.Errors));
            Assert.That(result.Validation.Errors.Count, Is.EqualTo(0));
            Assert.That(result.Workbook.TrashTypes.Count, Is.EqualTo(9));
            Assert.That(result.Workbook.Levels[0].ConfigVersion, Is.EqualTo("cai_rang_v3_3"));
            Assert.That(result.Workbook.Waves[0].RestSeconds, Is.EqualTo(16d));
            Assert.That(result.Workbook.Waves[0].BaleLifetimeSeconds, Is.EqualTo(15d));
            Assert.That(result.Workbook.Waves[0].TrashLifetimeSeconds, Is.EqualTo(17.5d));
            Assert.That(result.Workbook.Bosses[0].TimeLimitSeconds, Is.EqualTo(120d));
        }

        [Test]
        public void Validate_TrashTypesTrungTrashId_ThatBaiDungSheetVaDong()
        {
            BalanceWorkbookData wb = CreateValidWorkbookClone();
            wb.TrashTypes.Add(new TrashTypeRow
            {
                RowNumber = 11,
                TrashId = wb.TrashTypes[0].TrashId,
                DisplayName = "Trung",
                Category = "Organic",
                ScrapGoldPerItem = 1,
                DisposalGoldPerItem = 0,
                BlockSize = 16,
                BlocksPerSlot = 8
            });

            BalanceValidationResult validation = new BalanceValidator().Validate(wb);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(
                validation.Errors.Any(e => e.SheetName == "TrashTypes" && e.RowNumber == 11),
                Is.True);
        }

        [Test]
        public void Validate_WaveThieuTrashPool_ThatBaiDungSheetVaDong()
        {
            BalanceWorkbookData wb = CreateValidWorkbookClone();
            wb.Waves[0].TrashPoolId = "missing_pool";

            BalanceValidationResult validation = new BalanceValidator().Validate(wb);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(
                validation.Errors.Any(e => e.SheetName == "Waves" && e.RowNumber == wb.Waves[0].RowNumber),
                Is.True);
        }

        [Test]
        public void Validate_TrashPoolWeightAm_ThatBaiDungSheetVaDong()
        {
            BalanceWorkbookData wb = CreateValidWorkbookClone();
            wb.TrashPools[0].Weight = -5d;

            BalanceValidationResult validation = new BalanceValidator().Validate(wb);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(
                validation.Errors.Any(e => e.SheetName == "TrashPools" && e.RowNumber == wb.TrashPools[0].RowNumber),
                Is.True);
        }

        [Test]
        public void Validate_TrashPoolTongWeightBangKhong_ThatBaiDungSheet()
        {
            BalanceWorkbookData wb = CreateValidWorkbookClone();
            foreach (TrashPoolRow row in wb.TrashPools)
            {
                row.Weight = 0d;
            }

            BalanceValidationResult validation = new BalanceValidator().Validate(wb);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(validation.Errors.Any(e => e.SheetName == "TrashPools"), Is.True);
        }

        [Test]
        public void Validate_OrderLineQuantityMinLonHonMax_ThatBaiDungSheetVaDong()
        {
            BalanceWorkbookData wb = CreateValidWorkbookClone();
            wb.OrderLines[0].QuantityMin = 10;
            wb.OrderLines[0].QuantityMax = 4;

            BalanceValidationResult validation = new BalanceValidator().Validate(wb);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(
                validation.Errors.Any(e => e.SheetName == "OrderLines" && e.RowNumber == wb.OrderLines[0].RowNumber),
                Is.True);
        }

        [Test]
        public void ImportToAsset_FileLoi_GiuNguyenDuLieuTotTruocDo()
        {
            GameConfigAsset asset = ScriptableObject.CreateInstance<GameConfigAsset>();
            try
            {
                BalanceImportResult validResult = BalanceImporter.ImportToAsset(BalanceImporter.DefaultBalancePath, asset);
                Assert.That(validResult.IsSuccess, Is.True);

                BalanceImportResult failedResult = BalanceImporter.ImportToAsset("docs/non_existent_copy.xlsx", asset);
                Assert.That(failedResult.IsSuccess, Is.False);

                GameConfigSnapshot snapshot = asset.ToSnapshot();
                Assert.That(snapshot.ConfigVersion, Is.EqualTo("cai_rang_v3_3"));
                Assert.That(snapshot.TrashTypes.Count, Is.EqualTo(9));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }

        [Test]
        public void GameConfigAsset_ToSnapshot_KhopThongSoCaiRangV33()
        {
            GameConfigAsset asset = ScriptableObject.CreateInstance<GameConfigAsset>();
            try
            {
                BalanceImportResult result = BalanceImporter.ImportToAsset(BalanceImporter.DefaultBalancePath, asset);
                Assert.That(result.IsSuccess, Is.True);

                GameConfigSnapshot snapshot = asset.ToSnapshot();
                Assert.That(snapshot.TryGetLevel("cai_rang", out LevelConfigData level), Is.True);
                Assert.That(level.InitialScore, Is.EqualTo(1000));
                Assert.That(snapshot.TryGetWave("wave_cai_rang", out WaveConfigData wave), Is.True);
                Assert.That(wave.RestSeconds, Is.EqualTo(16d));
                Assert.That(snapshot.TryGetBoss("boss_cai_rang", out BossConfigData boss), Is.True);
                Assert.That(boss.TimeLimitSeconds, Is.EqualTo(120d));
                Assert.That(snapshot.TryGetScoring("cai_rang", out ScoringConfigData scoring), Is.True);
                Assert.That(scoring.ThreeStarMinScore, Is.EqualTo(900));
                Assert.That(snapshot.GetTrashPoolEntries("mixed_cai_rang").Count, Is.EqualTo(9));
                Assert.That(snapshot.GameplayRules.BinWarningRatio, Is.EqualTo(0.8f));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }

        [Test]
        public void ImportWorkbookToAsset_WorkbookRongChiHeader_ThatBaiVaGiuNguyenAssetTot()
        {
            GameConfigAsset asset = ScriptableObject.CreateInstance<GameConfigAsset>();
            try
            {
                BalanceImportResult validResult = BalanceImporter.ImportToAsset(BalanceImporter.DefaultBalancePath, asset);
                Assert.That(validResult.IsSuccess, Is.True);

                BalanceImportResult emptyResult = BalanceImporter.ImportWorkbookToAsset(new BalanceWorkbookData(), asset);
                Assert.That(emptyResult.IsSuccess, Is.False);
                Assert.That(
                    emptyResult.Validation.Errors.Any(e => e.SheetName == "Levels" && e.RowNumber == 2),
                    Is.True);
                Assert.That(
                    emptyResult.Validation.Errors.Any(e => e.SheetName == "TrashTypes" && e.RowNumber == 2),
                    Is.True);

                GameConfigSnapshot snapshot = asset.ToSnapshot();
                Assert.That(snapshot.ConfigVersion, Is.EqualTo("cai_rang_v3_3"));
                Assert.That(snapshot.Levels.Count, Is.EqualTo(1));
                Assert.That(snapshot.TrashTypes.Count, Is.EqualTo(9));
                Assert.That(snapshot.Waves[0].RestSeconds, Is.EqualTo(16d));
                Assert.That(snapshot.Bosses[0].TimeLimitSeconds, Is.EqualTo(120d));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }

        [Test]
        public void ImportWorkbookToAsset_TrungIdThieuPoolWeightAm_ThatBaiDungSheetDongVaGiuNguyenAssetTot()
        {
            GameConfigAsset asset = ScriptableObject.CreateInstance<GameConfigAsset>();
            try
            {
                BalanceImportResult validResult = BalanceImporter.ImportToAsset(BalanceImporter.DefaultBalancePath, asset);
                Assert.That(validResult.IsSuccess, Is.True);

                GameConfigSnapshot before = asset.ToSnapshot();

                BalanceWorkbookData duplicateIdWb = CreateValidWorkbookClone();
                duplicateIdWb.TrashTypes.Add(new TrashTypeRow
                {
                    RowNumber = 11,
                    TrashId = duplicateIdWb.TrashTypes[0].TrashId,
                    DisplayName = "Trung",
                    Category = "Organic",
                    ScrapGoldPerItem = 1,
                    DisposalGoldPerItem = 0,
                    BlockSize = 16,
                    BlocksPerSlot = 8
                });
                BalanceImportResult dupResult = BalanceImporter.ImportWorkbookToAsset(duplicateIdWb, asset);
                Assert.That(dupResult.IsSuccess, Is.False);
                Assert.That(
                    dupResult.Validation.Errors.Any(e => e.SheetName == "TrashTypes" && e.RowNumber == 11),
                    Is.True);
                AssertSnapshotMatches(before, asset.ToSnapshot());

                BalanceWorkbookData missingPoolWb = CreateValidWorkbookClone();
                int waveRowNum = missingPoolWb.Waves[0].RowNumber;
                missingPoolWb.Waves[0].TrashPoolId = "missing_pool";
                BalanceImportResult poolResult = BalanceImporter.ImportWorkbookToAsset(missingPoolWb, asset);
                Assert.That(poolResult.IsSuccess, Is.False);
                Assert.That(
                    poolResult.Validation.Errors.Any(e => e.SheetName == "Waves" && e.RowNumber == waveRowNum),
                    Is.True);
                AssertSnapshotMatches(before, asset.ToSnapshot());

                BalanceWorkbookData negativeWeightWb = CreateValidWorkbookClone();
                int trashPoolRowNum = negativeWeightWb.TrashPools[0].RowNumber;
                negativeWeightWb.TrashPools[0].Weight = -5d;
                BalanceImportResult weightResult = BalanceImporter.ImportWorkbookToAsset(negativeWeightWb, asset);
                Assert.That(weightResult.IsSuccess, Is.False);
                Assert.That(
                    weightResult.Validation.Errors.Any(e => e.SheetName == "TrashPools" && e.RowNumber == trashPoolRowNum),
                    Is.True);
                AssertSnapshotMatches(before, asset.ToSnapshot());
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }

        private static void AssertSnapshotMatches(GameConfigSnapshot before, GameConfigSnapshot after)
        {
            Assert.That(after.ConfigVersion, Is.EqualTo(before.ConfigVersion));
            Assert.That(after.Levels.Count, Is.EqualTo(before.Levels.Count));
            Assert.That(after.TrashTypes.Count, Is.EqualTo(before.TrashTypes.Count));
            Assert.That(after.TrashPools.Count, Is.EqualTo(before.TrashPools.Count));
            Assert.That(after.TrashPools[0].Weight, Is.EqualTo(before.TrashPools[0].Weight));
            Assert.That(after.Waves[0].TrashPoolId, Is.EqualTo(before.Waves[0].TrashPoolId));
        }

        private static BalanceWorkbookData CreateValidWorkbookClone()
        {
            BalanceImportResult baseResult = BalanceImporter.ImportAndValidate(BalanceImporter.DefaultBalancePath);
            Assert.That(baseResult.IsSuccess, Is.True);
            return baseResult.Workbook;
        }
    }
}
