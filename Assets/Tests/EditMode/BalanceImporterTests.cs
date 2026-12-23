using System.Linq;
using GreenFactory.Editor.BalanceImporter;
using NUnit.Framework;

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

        private static BalanceWorkbookData CreateValidWorkbookClone()
        {
            BalanceImportResult baseResult = BalanceImporter.ImportAndValidate(BalanceImporter.DefaultBalancePath);
            Assert.That(baseResult.IsSuccess, Is.True);
            return baseResult.Workbook;
        }
    }
}
