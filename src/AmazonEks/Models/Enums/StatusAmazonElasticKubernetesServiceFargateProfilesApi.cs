using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the Fargate profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticKubernetesServiceFargateProfilesApi>))]
public sealed class StatusAmazonElasticKubernetesServiceFargateProfilesApi : OpenStringEnum<StatusAmazonElasticKubernetesServiceFargateProfilesApi>
{
    private StatusAmazonElasticKubernetesServiceFargateProfilesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticKubernetesServiceFargateProfilesApi Creating = new("CREATING");

    public static readonly StatusAmazonElasticKubernetesServiceFargateProfilesApi Active = new("ACTIVE");

    public static readonly StatusAmazonElasticKubernetesServiceFargateProfilesApi Deleting = new("DELETING");

    public static readonly StatusAmazonElasticKubernetesServiceFargateProfilesApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonElasticKubernetesServiceFargateProfilesApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onDeleting,
        Action onCreateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
