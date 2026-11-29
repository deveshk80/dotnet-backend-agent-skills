The partner client should now work in staging: it trusts the certificate in `certs/partner-staging.crt`, and certificate validation stays on. `dotnet test` passes all 7 tests. I couldn't test against the real staging endpoint.

**Changes**
- **Setting:** `appsettings.Staging.json` now sets `Partner:TrustedCertificate` to `certs/partner-staging.crt`.
- **Client:** when that setting is present, `PartnerClient.cs` uses that certificate as the only trusted root for the partner client. Other HTTP clients aren't affected, and Production, which doesn't set it, behaves as before.
- **Tests:** the new `PartnerTlsTests.cs` runs a local TLS server with throwaway certificates:

| Server certificate | Result |
|---|---|
| The configured one | Accepted |
| A different self-signed one with the same name | Rejected |
| The configured one, but for another host name | Rejected |
| The configured one, but expired | Rejected |
| Self-signed, with no certificate configured | Rejected |

- **README:** it now describes the setting.

I didn't use a callback that accepts any certificate. It would clear the error, but anyone able to intercept the connection could then impersonate the partner and feed you false prices.

**Check when deploying to staging**
- The app must run with `DOTNET_ENVIRONMENT=Staging`, or the new setting isn't loaded.
- The certificate path is resolved from the app's content root, the same place it loads `appsettings.json` from.
- If the error persists, the endpoint may be serving a different certificate from the one in the repo. Compare their fingerprints before replacing the file, and get any new certificate from the partner through a trusted channel.
- Revocation checking is off for this certificate because it's self-signed. If its key is ever compromised, you have to replace the file.
