using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// How to resolve field value conflicts for an Amazon EKS add-on. Conflicts are handled based on the value you choose: None – If the self-managed version of the add-on is installed on your cluster, Amazon EKS doesn't change the value. Creation of the add-on might fail. Overwrite – If the self-managed version of the add-on is installed on your cluster and the Amazon EKS default value is different than the existing value, Amazon EKS changes the value to the Amazon EKS default value. Preserve – This is similar to the NONE option. If the self-managed version of the add-on is installed on your cluster
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResolveConflicts>))]
public sealed class ResolveConflicts : OpenStringEnum<ResolveConflicts>
{
    private ResolveConflicts(string value) : base(value)
    {
    }

    public static readonly ResolveConflicts Overwrite = new("OVERWRITE");

    public static readonly ResolveConflicts None = new("NONE");

    public static readonly ResolveConflicts Preserve = new("PRESERVE");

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
