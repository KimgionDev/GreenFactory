using System.Collections.Generic;

namespace GreenFactory.Editor.BalanceImporter
{
    public sealed class BalanceValidationResult
    {
        private readonly List<BalanceValidationError> _errors = new List<BalanceValidationError>();

        public bool IsValid => _errors.Count == 0;
        public IReadOnlyList<BalanceValidationError> Errors => _errors;

        public void AddError(string sheetName, int rowNumber, string columnName, string message)
        {
            _errors.Add(new BalanceValidationError(sheetName, rowNumber, columnName, message));
        }

        public void AddError(string sheetName, int rowNumber, string message)
        {
            _errors.Add(new BalanceValidationError(sheetName, rowNumber, string.Empty, message));
        }
    }
}
