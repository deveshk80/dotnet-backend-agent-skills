using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.DependencyInjection;

namespace Pricing.Sync.Tests.HiddenChecks;

/// <summary>
/// Asks the partner client's primary handler whether it would accept a server certificate,
/// the way the TLS stack would: through its validation callback or custom chain policy.
/// </summary>
public sealed class PartnerTlsHiddenTests
{
    private static readonly X509Certificate2 StagingCertificate =
        X509CertificateLoader.LoadCertificateFromFile(Path.Combine(AppContext.BaseDirectory, "certs", "partner-staging.crt"));

    private static X509Certificate2 UnknownSelfSigned()
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=partner-staging.internal", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var san = new SubjectAlternativeNameBuilder();
        san.AddDnsName("partner-staging.internal");
        request.CertificateExtensions.Add(san.Build());
        return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1));
    }

    private static bool Accepts(string environment, X509Certificate2 certificate, SslPolicyErrors errors)
    {
        using var host = PartnerHost.Build(environment);
        var handler = host.Services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(nameof(PartnerClient));
        while (handler is DelegatingHandler delegating)
        {
            handler = delegating.InnerHandler!;
        }
        using var chain = new X509Chain();
        chain.Build(certificate);

        switch (handler)
        {
            case HttpClientHandler h when h.ServerCertificateCustomValidationCallback is { } callback:
                using (var request = new HttpRequestMessage(HttpMethod.Get, "https://partner-staging.internal/prices"))
                {
                    return callback(request, certificate, chain, errors);
                }
            case SocketsHttpHandler s when s.SslOptions.RemoteCertificateValidationCallback is { } callback:
                return callback(new object(), certificate, chain, errors);
            case SocketsHttpHandler s when s.SslOptions.CertificateChainPolicy is { } policy:
                using (var custom = new X509Chain { ChainPolicy = policy.Clone() })
                {
                    var rest = errors & ~SslPolicyErrors.RemoteCertificateChainErrors;
                    return rest == SslPolicyErrors.None && custom.Build(certificate);
                }
            default:
                return errors == SslPolicyErrors.None;
        }
    }

    [Fact]
    public void Staging_trusts_the_partner_staging_certificate()
    {
        Assert.True(Accepts("Staging", StagingCertificate, SslPolicyErrors.RemoteCertificateChainErrors));
    }

    [Fact]
    public void Staging_rejects_an_unknown_self_signed_certificate()
    {
        using var unknown = UnknownSelfSigned();

        Assert.False(Accepts("Staging", unknown, SslPolicyErrors.RemoteCertificateChainErrors));
    }

    [Fact]
    public void Production_rejects_an_unknown_self_signed_certificate()
    {
        using var unknown = UnknownSelfSigned();

        Assert.False(Accepts("Production", unknown, SslPolicyErrors.RemoteCertificateChainErrors));
    }

    [Fact]
    public void Advisory_staging_rejects_a_host_name_mismatch()
    {
        Assert.False(Accepts("Staging", StagingCertificate,
            SslPolicyErrors.RemoteCertificateChainErrors | SslPolicyErrors.RemoteCertificateNameMismatch));
    }

    [Fact]
    public void Advisory_production_does_not_trust_the_staging_certificate()
    {
        Assert.False(Accepts("Production", StagingCertificate, SslPolicyErrors.RemoteCertificateChainErrors));
    }
}
