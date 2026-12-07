using System.Net.Http;
using AmazonEks.Api;
using AmazonEks.Core;
using AmazonEks.Core.Configuration;
using AmazonEks.Core.Logging;
using AmazonEks.Core.Models;

namespace AmazonEks;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Elastic Kubernetes Service. 5 operation(s).
/// </summary>
public sealed class AmazonEksClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEksClient(HttpClient httpClient, AmazonEksClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEksClient/2017-11-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-11-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EKS_LOG"),
            "AmazonEksClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessEntries AccessEntries => field ??= new AccessEntries(_rawClient, _server, _auth);

    public AccessPolicies AccessPolicies => field ??= new AccessPolicies(_rawClient, _server, _auth);

    public AddOns AddOns => field ??= new AddOns(_rawClient, _server, _auth);

    public Capabilities Capabilities => field ??= new Capabilities(_rawClient, _server, _auth);

    public CertificateAuthorities CertificateAuthorities =>
        field ??= new CertificateAuthorities(_rawClient, _server, _auth);

    public Clusters Clusters => field ??= new Clusters(_rawClient, _server, _auth);

    public EksAnywhereSubscriptions EksAnywhereSubscriptions =>
        field ??= new EksAnywhereSubscriptions(_rawClient, _server, _auth);

    public FargateProfiles FargateProfiles => field ??= new FargateProfiles(_rawClient, _server, _auth);

    public IdentityProviderConfigs IdentityProviderConfigs =>
        field ??= new IdentityProviderConfigs(_rawClient, _server, _auth);

    public NodeGroups NodeGroups => field ??= new NodeGroups(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PodIdentityAssociations PodIdentityAssociations =>
        field ??= new PodIdentityAssociations(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Updates Updates => field ??= new Updates(_rawClient, _server, _auth);
}
