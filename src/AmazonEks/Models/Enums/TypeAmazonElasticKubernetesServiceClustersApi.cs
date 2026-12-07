using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticKubernetesServiceClustersApi>))]
public sealed class TypeAmazonElasticKubernetesServiceClustersApi : OpenStringEnum<TypeAmazonElasticKubernetesServiceClustersApi>
{
    private TypeAmazonElasticKubernetesServiceClustersApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticKubernetesServiceClustersApi Api = new("api");

    public static readonly TypeAmazonElasticKubernetesServiceClustersApi Audit = new("audit");

    public static readonly TypeAmazonElasticKubernetesServiceClustersApi Authenticator = new("authenticator");

    public static readonly TypeAmazonElasticKubernetesServiceClustersApi ControllerManager = new("controllerManager");

    public static readonly TypeAmazonElasticKubernetesServiceClustersApi Scheduler = new("scheduler");

    public TResult Match<TResult>(Func<TResult> onApi,
        Func<TResult> onAudit,
        Func<TResult> onAuthenticator,
        Func<TResult> onControllerManager,
        Func<TResult> onScheduler,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Api => onApi(),
            _ when this == Audit => onAudit(),
            _ when this == Authenticator => onAuthenticator(),
            _ when this == ControllerManager => onControllerManager(),
            _ when this == Scheduler => onScheduler(),
            _ => otherwise(Value)
        };

    public void Match(Action onApi,
        Action onAudit,
        Action onAuthenticator,
        Action onControllerManager,
        Action onScheduler,
        Action<string> otherwise)
    {
        if (this == Api) onApi();
        else if (this == Audit) onAudit();
        else if (this == Authenticator) onAuthenticator();
        else if (this == ControllerManager) onControllerManager();
        else if (this == Scheduler) onScheduler();
        else otherwise(Value);
    }
}
