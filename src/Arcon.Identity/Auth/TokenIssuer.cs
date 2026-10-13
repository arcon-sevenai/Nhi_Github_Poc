using System;

namespace Arcon.Identity.Auth
{
    /// <summary>
    /// Issues service tokens.
    ///
    /// The signing key below is REMOVED in a later commit. After that commit the
    /// identity must still appear in the inventory, with status
    /// "Removed from code, still in git history" -- deleting a secret from the
    /// working tree does not rotate it, and the inventory has to keep saying so.
    /// </summary>
    public static class TokenIssuer
    {
        // HARDCODED-SECRET-KEY -> SensitiveVariableCodeScan
        // (HARDCODED-SECRET-KEY has no dedicated enum value, so it folds into the
        //  generic type while ScanRuleId still records the specific rule.)
        private const string signing_key = "Kp2mQx9Lw4TdZr7Hq2VbNmXp9RtLw4Kd";

        // JWT -> JwtTokenCodeScan
        private const string bootstrapToken =
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJzdmMtYmlsbGluZyIsImlhdCI6MTcwMDAwMDAwMH0.4Kd8Zc1YeH3UaJ6Hq2VbNmXp9RtLw4Td";

        public static string Issue(string subject) => bootstrapToken;

        public static string Sign(string payload) => signing_key + payload;
    }
}
