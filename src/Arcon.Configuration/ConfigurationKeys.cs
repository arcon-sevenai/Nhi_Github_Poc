namespace Arcon.Configuration
{
    /// <summary>
    /// NEGATIVE FIXTURES.
    ///
    /// Every constant here is the NAME of a configuration entry, not its value.
    /// Naive secret scanners flag all of these. None of them should appear in the
    /// inventory -- if any does, the configuration-key-constant suppression has
    /// regressed and the inventory will fill with noise.
    /// </summary>
    public static class ConfigurationKeys
    {
        public const string ApiKey = "Billing:ApiKey";
        public const string ClientSecret = "Azure:ClientSecret";
        public const string ConnectionString = "ConnectionStrings:Reporting";
        public const string AccessToken = "Github:AccessToken";
        public const string SigningKey = "Identity:SigningKey";

        // A value that is plainly a placeholder.
        public const string DefaultPassword = "changeme";

        // A documented example, not a credential.
        public const string ExampleApiKey = "your-api-key-here";
    }
}
