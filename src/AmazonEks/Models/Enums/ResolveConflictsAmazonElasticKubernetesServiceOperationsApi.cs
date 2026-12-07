using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// How to resolve field value conflicts for an Amazon EKS add-on if you've changed a value from the Amazon EKS default value. Conflicts are handled based on the option you choose: None – Amazon EKS doesn't change the value. The update might fail. Overwrite – Amazon EKS overwrites the changed value back to the Amazon EKS default value. Preserve – Amazon EKS preserves the value. If you choose this option, we recommend that you test any field and value changes on a non-production cluster before updating the add-on on your production cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolveConflictsAmazonElasticKubernetesServiceOperationsApi>))]
public sealed class ResolveConflictsAmazonElasticKubernetesServiceOperationsApi : OpenStringEnum<ResolveConflictsAmazonElasticKubernetesServiceOperationsApi>
{
    private ResolveConflictsAmazonElasticKubernetesServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ResolveConflictsAmazonElasticKubernetesServiceOperationsApi Overwrite = new("OVERWRITE");

    public static readonly ResolveConflictsAmazonElasticKubernetesServiceOperationsApi None = new("NONE");

    public static readonly ResolveConflictsAmazonElasticKubernetesServiceOperationsApi Preserve = new("PRESERVE");

    public TResult Match<TResult>(Func<TResult> onOverwrite,
        Func<TResult> onNone,
        Func<TResult> onPreserve,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Overwrite => onOverwrite(),
            _ when this == None => onNone(),
            _ when this == Preserve => onPreserve(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverwrite, Action onNone, Action onPreserve, Action<string> otherwise)
    {
        if (this == Overwrite) onOverwrite();
        else if (this == None) onNone();
        else if (this == Preserve) onPreserve();
        else otherwise(Value);
    }
}
