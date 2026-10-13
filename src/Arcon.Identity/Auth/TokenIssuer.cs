using System;

namespace Arcon.Identity.Auth
{
    /// <summary>
    /// Issues service tokens.
    ///
    /// The signing key was moved out of source in this commit. The inventory must
    /// STILL carry it, with status "Removed from code, still in git history":
    /// deleting a secret from the working tree does not rotate it, and it stays
    /// readable in every clone. The JWT below is untouched and must stay "Live in code".
    /// </summary>
    public static class TokenIssuer
    {
        // Moved to configuration. NEGATIVE: a runtime read, not a hardcoded secret.
        private static readonly string signing_key =
            Environment.GetEnvironmentVariable("IDENTITY_SIGNING_KEY") ?? string.Empty;

        // JWT -> JwtTokenCodeScan. Deliberately NOT removed: stays live.
        private const string bootstrapToken =
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJzdmMtYmlsbGluZyIsImlhdCI6MTcwMDAwMDAwMH0.4Kd8Zc1YeH3UaJ6Hq2VbNmXp9RtLw4Td";

        public static string Issue(string subject) => bootstrapToken;

        public static string Sign(string payload) => signing_key + payload;
    }
}
