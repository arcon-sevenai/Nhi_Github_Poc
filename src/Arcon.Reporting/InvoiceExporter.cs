using System.Net.Http;

namespace Arcon.Reporting
{
    /// <summary>
    /// Exports invoices for the finance team.
    ///
    /// This file exists ONLY on the feature/reporting branch, and it reuses the
    /// billing API key verbatim. Two things are being checked:
    ///   1. the inventory reports ONE identity for that value, with TWO locations,
    ///      not two separate identities;
    ///   2. the Branches attribute lists both main and feature/reporting, because
    ///      the value is readable from both.
    /// </summary>
    public class InvoiceExporter
    {
        // Same value as Arcon.Billing/Services/PaymentGatewayClient.cs
        private const string api_key = "sk_live_9Fq2VbNmXp7RtLw4Kd8Zc1YeH3Ua";

        // HARDCODED-CLIENT-SECRET -> OauthClientSecretCodeScan
        // Branch-only: must be attributed to feature/reporting alone.
        private const string client_secret = "bR4Nc8Hq2VbNmXp9RtLw4Kd8Zc1YeH3U";

        private readonly HttpClient _http;

        public InvoiceExporter(HttpClient http) => _http = http;

        public void Configure() => _http.DefaultRequestHeaders.Add("X-Api-Key", api_key);
    }
}
