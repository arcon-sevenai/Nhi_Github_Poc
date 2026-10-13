using Xunit;

namespace Arcon.Billing.Tests
{
    /// <summary>
    /// NEGATIVE FIXTURES.
    ///
    /// Two independent suppressions should apply to everything here:
    ///   1. the path contains "tests", so the file environment resolves to "test";
    ///   2. the values are fixture-shaped (short dictionary words).
    ///
    /// Nothing in this file should reach the inventory.
    /// </summary>
    public class PaymentGatewayClientTests
    {
        private const string testPassword = "test123";
        private const string samplePassword = "password123";
        private const string expiredToken = "expired-token-value";
        private const string oldClientSecret = "old-client-secret";
        private const string dummyApiKey = "dummy-api-key";

        [Fact]
        public void ChargeUsesConfiguredKey()
        {
            Assert.NotEqual(testPassword, samplePassword);
            Assert.NotEqual(expiredToken, oldClientSecret);
            Assert.NotNull(dummyApiKey);
        }
    }
}
