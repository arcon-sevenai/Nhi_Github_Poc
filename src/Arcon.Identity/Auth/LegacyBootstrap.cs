namespace Arcon.Identity.Auth
{
    /// <summary>
    /// Legacy bootstrap path, kept only until the new issuer is rolled out.
    ///
    /// This file is added AFTER feature/reporting branched and deleted again on
    /// main, so the secret below exists on no branch's current code. It is the
    /// "removed everywhere" case: the inventory must still carry it, because it
    /// stays readable in git history and in every existing clone.
    /// </summary>
    public static class LegacyBootstrap
    {
        // HARDCODED-API-KEY -> ApiKeyCodeScan. Main-only, later deleted.
        private const string api_key = "lg_4TdZr7Kp2mQx9Lw4Hq2VbNmXp9RtLw";

        public static string Key() => api_key;
    }
}
