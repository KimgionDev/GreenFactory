namespace GreenFactory.Domain
{
    /// <summary>
    /// Pure single-line ASCII formatter for diagnostic logs.
    /// </summary>
    public static class LogLine
    {
        public static string Format(string tag, string evt, string data = "")
        {
            string safeTag = SanitizeSingleLine(tag);
            string safeEvt = SanitizeSingleLine(evt);
            string safeData = SanitizeSingleLine(data);

            string prefix = $"[GF][{safeTag}] evt={safeEvt}";
            return string.IsNullOrEmpty(safeData) ? prefix : $"{prefix} {safeData}";
        }

        private static string SanitizeSingleLine(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value
                .Replace("\r\n", " ")
                .Replace('\r', ' ')
                .Replace('\n', ' ')
                .Trim();
        }
    }
}
