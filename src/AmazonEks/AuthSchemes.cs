using AmazonEks.Core;
using AmazonEks.Core.Authentication;
using AmazonEks.Core.Authentication.ApiKey;

namespace AmazonEks;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEksClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EKS_SIGV4"));
    }
}
