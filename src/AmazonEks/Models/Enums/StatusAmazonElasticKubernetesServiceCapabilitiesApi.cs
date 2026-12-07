using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the cancellation. Valid values are InProgress, Failed, and Successful.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticKubernetesServiceCapabilitiesApi>))]
public sealed class StatusAmazonElasticKubernetesServiceCapabilitiesApi : OpenStringEnum<StatusAmazonElasticKubernetesServiceCapabilitiesApi>
{
    private StatusAmazonElasticKubernetesServiceCapabilitiesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticKubernetesServiceCapabilitiesApi InProgress = new("InProgress");

    public static readonly StatusAmazonElasticKubernetesServiceCapabilitiesApi Failed = new("Failed");

    public static readonly StatusAmazonElasticKubernetesServiceCapabilitiesApi Successful = new("Successful");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onSuccessful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Successful => onSuccessful(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onFailed, Action onSuccessful, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Successful) onSuccessful();
        else otherwise(Value);
    }
}
