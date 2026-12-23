namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class BalanceValidationError
    {
        public string SheetName { get; }
        public int RowNumber { get; }
        public string ColumnName { get; }
        public string Message { get; }

        public BalanceValidationError(string sheetName, int rowNumber, string columnName, string message)
        {
            SheetName = sheetName ?? string.Empty;
            RowNumber = rowNumber;
            ColumnName = columnName ?? string.Empty;
            Message = message ?? string.Empty;
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(ColumnName)
                ? $"[{SheetName}:row {RowNumber}] {Message}"
                : $"[{SheetName}:row {RowNumber} ({ColumnName})] {Message}";
        }
    }
}
