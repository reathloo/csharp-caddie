# Security policy

CSharp Caddie is currently a pre-1.0 research preview. Security fixes target the
latest `main` branch rather than a separately maintained release line.

## Reporting a vulnerability

Use GitHub's private vulnerability-reporting flow from the repository's
**Security** tab. Do not open a public issue for a vulnerability that could put
users or contributors at risk.

Include the affected file or commit, expected impact, reproduction steps, and
any suggested mitigation. Please avoid including real credentials or unrelated
personal data in the report.

## Verifier trust boundary

[`verification/cases.json`](verification/cases.json) contains C# source that the
local verifier compiles and executes. Treat changes to that registry and to the
verifier itself as executable-code changes:

- inspect the diff before running verification from an untrusted branch;
- do not add secrets to test environments or fixtures;
- use isolated or disposable environments for untrusted contributions;
- keep workflow permissions read-only unless a specific job requires more.
