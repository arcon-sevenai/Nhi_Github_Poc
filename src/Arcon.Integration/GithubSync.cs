using System.Net.Http;

namespace Arcon.Integration
{
    /// <summary>
    /// Mirrors issues into the internal tracker.
    ///
    /// Introduced in a LATER commit than the billing service, so "Introduced In"
    /// must name this commit and its date, not the repository's first commit.
    /// </summary>
    public class GithubSync
    {
        // GITHUB-TOKEN -> GithubTokenCodeScan
        private const string githubToken = "ghp_Hq2VbNmXp9RtLw4Kd8Zc1YeH3UaJ6Kp2mQx";

        // HARDCODED-CREDENTIAL -> SensitiveVariableCodeScan
        private const string credentials = "svc9Fq2VbNmXp7RtLw4Kd8Zc1Ye";

        private readonly HttpClient _http;

        public GithubSync(HttpClient http) => _http = http;

        public void Configure()
        {
            _http.DefaultRequestHeaders.Add("Authorization", "token " + githubToken);
        }
    }
}
