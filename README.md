# NHI GitHub code-scan test corpus

A deliberately planted repository for the Admin Console GitHub code-scan NHI
discovery. Every credential here is **synthetic and non-functional** — structurally
valid so the detection rules match, but useless if exfiltrated.

Do not add real credentials to this repository, and do not reuse these values
anywhere. `.md` files are not scanned, which is why this file can describe the
fixtures without becoming a finding itself.

## What the history is testing

The commit graph is the test, not just the file contents. A single commit would
only exercise the regex rules and none of the lifecycle logic.

```
* 1efeb19  Drop the legacy bootstrap path          <- removed EVERYWHERE
* 35a1e4e  Add the legacy bootstrap path           <- main-only, after the branch point
* 9502c54  Rename the Slack notifier               <- rename tracking
* 2522f3f  Move the signing key to configuration   <- removed on main, still live on the branch
| * 33840ed  Add invoice exporter                  <- branch-only + duplicate value
|/
* 277d72f  Add GitHub sync and Slack alerts        <- introduced later than the first commit
* d91a59d  Add billing, identity and reporting     <- the initial secrets
```

| Behaviour under test | How |
|---|---|
| Baseline pass | `PaymentGatewayClient.cs` is never touched after the first commit, so only the tree walk reaches it |
| Introduced-in attribution | secrets added at `277d72f` must not be dated to the first commit |
| Removed everywhere | `LegacyBootstrap.cs` is added then deleted, and must still be inventoried |
| Removed on one branch only | the signing key is gone from `main` but live on `feature/reporting` |
| Rename tracking | `slack_notifier.py` becomes `alert_publisher.py` |
| One identity per value | the billing API key appears in two files and must collapse to one row |
| Branch attribution | `client_secret` in the exporter belongs to `feature/reporting` alone |

## Positive fixtures

Positives live under realistic paths. This matters: any path containing `test`,
`tests`, `qa`, `sandbox` or `staging` resolves the file environment to "test" and
changes scoring, so a positive fixture placed there would prove nothing.

| File | Rules |
|---|---|
| `src/Arcon.Billing/Services/PaymentGatewayClient.cs` | API key, connection string, password |
| `src/Arcon.Identity/Auth/TokenIssuer.cs` | JWT, signing key |
| `src/Arcon.Integration/GithubSync.cs` | GitHub token, credential |
| `src/Arcon.Notifications/alert_publisher.py` | Slack token, refresh token |
| `src/Arcon.Reporting/InvoiceExporter.cs` | client secret, duplicate API key |
| `config/appsettings.Production.json` | client id, client secret, connection string |
| `config/service-account.yaml` | private key, access token |
| `deploy/provision.sh` | AWS access key, bearer token, basic auth |

Values avoid dash-separated dictionary words, which the fixture-shape detector
treats as placeholders.

## Negative fixtures

These must **not** appear in the inventory. False positives are what make an
inventory unusable, so they are tested as deliberately as the positives.

| File | Why it must be ignored |
|---|---|
| `src/Arcon.Configuration/ConfigurationKeys.cs` | constants holding config key *names*, not values |
| `tests/Arcon.Billing.Tests/PaymentGatewayClientTests.cs` | test path plus fixture-shaped values |
| `config/appsettings.Example.json` | `${VAR}` and `<placeholder>` templates |
| scattered in the positive files | `os.environ`, `Environment.GetEnvironmentVariable`, `$VAR` |

## Running the scan without the bot

The harness at `../scan-harness` compiles the real scanner source from the bots
repository, reproduces the exact flat rows the connector builds, and runs the same
entry points the converter calls.

```
cd ../scan-harness
dotnet run
```

It exits non-zero if an expectation fails. It does not cover GitHub pagination,
the `{{...}}` substitution engine, or `ListAddObject` accumulation — those exist
only inside the bot.
