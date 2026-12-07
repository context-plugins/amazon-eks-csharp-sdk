using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the managed node group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticKubernetesServiceNodeGroupsApi>))]
public sealed class StatusAmazonElasticKubernetesServiceNodeGroupsApi : OpenStringEnum<StatusAmazonElasticKubernetesServiceNodeGroupsApi>
{
    private StatusAmazonElasticKubernetesServiceNodeGroupsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi Creating = new("CREATING");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi Active = new("ACTIVE");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi Updating = new("UPDATING");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi Deleting = new("DELETING");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusAmazonElasticKubernetesServiceNodeGroupsApi Degraded = new("DEGRADED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteFailed,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onCreateFailed,
        Action onDeleteFailed,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
