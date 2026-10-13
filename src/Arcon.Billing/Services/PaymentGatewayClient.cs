using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Arcon.Billing.Services
{
    /// <summary>
    /// Talks to the upstream card processor.
    ///
    /// This file is deliberately never modified again after the first commit, so it
    /// is only reachable through the baseline pass. If the inventory misses what is
    /// in here, the baseline tree walk is not running.
    /// </summary>
    public class PaymentGatewayClient
    {
        // HARDCODED-API-KEY -> ApiKeyCodeScan
        // The same value also appears in Arcon.Reporting/InvoiceExporter.cs, so the
        // two must collapse into ONE identity with TWO locations.
        private const string api_key = "sk_live_9Fq2VbNmXp7RtLw4Kd8Zc1YeH3Ua";

        // CONNECTION-STRING -> DBConnectionStringCodeScan
        private const string connectionString =
            "Server=prod-sql-07.arcon.internal;Database=Billing;User Id=svc_billing;Password=Zr7Kp2mQx9Lw4Td;";

        // HARDCODED-PASSWORD -> HardcodedPasswordCodeScan
        private const string password = "Qx9Lw4TdZr7Kp2mV";

        private readonly HttpClient _http;

        public PaymentGatewayClient(HttpClient http) => _http = http;

        // NEGATIVE: a runtime lookup is not a hardcoded secret and must not be flagged.
        private static string ResolveWebhookSecret() =>
            Environment.GetEnvironmentVariable("BILLING_WEBHOOK_SECRET") ?? string.Empty;

        public async Task<string> ChargeAsync(string customerId, decimal amount)
        {
            _http.DefaultRequestHeaders.Add("X-Api-Key", api_key);
            var response = await _http.PostAsync(
                $"https://payments.example.net/v2/charges?customer={customerId}&amount={amount}",
                null);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
