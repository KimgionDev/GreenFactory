using UnityEditor;
using UnityEngine;

namespace GreenFactory.Editor.BalanceImporter
{
    /// <summary>
    /// Entry point and Unity Editor menu commands for validating and importing GreenFactory_Balance.xlsx.
    /// </summary>
    public static class BalanceImporter
    {
        public const string DefaultBalancePath = "docs/GreenFactory_Balance.xlsx";

        public static BalanceImportResult ImportAndValidate(string xlsxPath)
        {
            var validation = new BalanceValidationResult();
            var reader = new BalanceExcelReader();
            BalanceWorkbookData workbook = reader.Read(xlsxPath, validation);

            if (workbook != null)
            {
                var validator = new BalanceValidator();
                validator.Validate(workbook, validation);
            }

            return new BalanceImportResult(workbook, validation);
        }

        [MenuItem("GreenFactory/Balance/Validate Balance Excel")]
        public static void ValidateDefaultBalanceMenu()
        {
            RunMenuCommand(isImport: false);
        }

        [MenuItem("GreenFactory/Balance/Import Balance Excel")]
        public static void ImportDefaultBalanceMenu()
        {
            RunMenuCommand(isImport: true);
        }

        private static void RunMenuCommand(bool isImport)
        {
            BalanceImportResult result = ImportAndValidate(DefaultBalancePath);
            if (!result.IsSuccess)
            {
                foreach (BalanceValidationError error in result.Validation.Errors)
                {
                    Debug.LogError(error.ToString());
                }

                Debug.LogError(
                    $"[BalanceImporter] Validation failed with {result.Validation.Errors.Count} error(s). Aborting without modifying existing assets.");
                return;
            }

            BalanceWorkbookData wb = result.Workbook;
            string actionLabel = isImport ? "Import validation passed (asset generation in PR 2)" : "Validation passed";
            Debug.Log(
                $"[BalanceImporter] {actionLabel}: " +
                $"Levels={wb.Levels.Count}, TrashTypes={wb.TrashTypes.Count}, TrashPools={wb.TrashPools.Count}, " +
                $"Waves={wb.Waves.Count}, OrderBoards={wb.OrderBoards.Count}, OrderTemplates={wb.OrderTemplates.Count}, " +
                $"OrderPools={wb.OrderPools.Count}, OrderLines={wb.OrderLines.Count}, Recipes={wb.Recipes.Count}, " +
                $"Upgrades={wb.Upgrades.Count}, Bosses={wb.Bosses.Count}, Scoring={wb.Scoring.Count}.");
        }
    }
}
