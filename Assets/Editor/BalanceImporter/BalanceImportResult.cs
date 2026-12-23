namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class BalanceImportResult
    {
        public BalanceWorkbookData Workbook { get; }
        public BalanceValidationResult Validation { get; }
        public bool IsSuccess => Workbook != null && Validation != null && Validation.IsValid;

        public BalanceImportResult(BalanceWorkbookData workbook, BalanceValidationResult validation)
        {
            Workbook = workbook;
            Validation = validation ?? new BalanceValidationResult();
        }
    }
}
