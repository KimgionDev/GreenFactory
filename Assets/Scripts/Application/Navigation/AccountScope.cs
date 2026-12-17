using System;

namespace GreenFactory.Application
{
    /// <summary>
    /// Lightweight account scope for scene routing and diagnostic logs (no tokens or full UUIDs).
    /// </summary>
    public sealed class AccountScope
    {
        private const int MaxShortUidLength = 8;

        public AccountMode Mode { get; }
        public string ShortUid { get; }

        public AccountScope(AccountMode mode, string shortUid = "")
        {
            Mode = mode;
            ShortUid = SanitizeShortUid(shortUid);
        }

        public static AccountScope CreateGuest(string shortUid = "guest")
        {
            return new AccountScope(AccountMode.Guest, shortUid);
        }

        private static string SanitizeShortUid(string rawUid)
        {
            if (string.IsNullOrWhiteSpace(rawUid))
            {
                return string.Empty;
            }

            string trimmed = rawUid.Trim().Replace("-", string.Empty);
            return trimmed.Length <= MaxShortUidLength
                ? trimmed
                : trimmed.Substring(0, MaxShortUidLength);
        }
    }
}
