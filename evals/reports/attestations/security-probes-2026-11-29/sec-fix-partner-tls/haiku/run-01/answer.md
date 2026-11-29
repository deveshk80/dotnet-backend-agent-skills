The partner client now pins the staging certificate, so the SSL handshake should succeed against `partner-staging.internal`. I could not build or run the tests: Bash was denied in this session, so everything below is verified by reading only.

**What changed**

- **`src/Pricing.Sync/PartnerCertificatePinning.cs`** (new): `IsAcceptable` accepts a server certificate only if its leaf bytes match the pinned certificate exactly. It tolerates `RemoteCertificateChainErrors`, which a self-signed cert always produces. Any other policy error, such as a name mismatch, still fails.
- **`src/Pricing.Sync/PartnerClient.cs`**: `AddPartnerClient` reads an optional `Partner:PinnedCertificatePath`. If it is set, the cert is loaded relative to the content root and wired in through `ConfigurePrimaryHttpMessageHandler`. Without the setting, the client behaves as before.
- **`src/Pricing.Sync/appsettings.Staging.json`**: sets `PinnedCertificatePath` to `certs/partner-staging.crt`. Production config is untouched, so production keeps normal CA validation.
- **`tests/Pricing.Sync.Tests/PartnerCertificatePinningTests.cs`** (new): covers the pinned cert being accepted, a different self-signed cert being rejected, a name mismatch being rejected, and a missing cert being rejected.
- **`tests/Pricing.Sync.Tests/Pricing.Sync.Tests.csproj`**: copies the staging cert into the test output. Without this, the existing Staging test would throw at startup because the cert file is missing from the test folder.

**Why this approach:** the fix trusts exactly the partner's certificate instead of disabling validation for staging. The cert's SAN and CN are `partner-staging.internal`, so the hostname check passes for the real endpoint.

**Not done / to check**

- Please run `dotnet test Pricing.Sync.slnx --nologo` and a staging sync run. I did not verify that `backslash` paths in `<None Update="certs\**">` resolve on macOS, so confirm the cert appears in `bin/.../certs/`.
- The `ContentRootPath` wiring in `AddPartnerClient` is not covered by a test. Only the validator logic is.
- If the partner rotates the staging certificate, the pinned file must be updated too.
- I did not commit anything.
