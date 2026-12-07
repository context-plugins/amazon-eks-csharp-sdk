using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The configuration for the behavior to follow during a node group version update of this managed node group. You choose between two possible strategies for replacing nodes during an UpdateNodegroupVersion action. An Amazon EKS managed node group updates by replacing nodes with new nodes of newer AMI versions in parallel. The update strategy changes the managed node update behavior of the managed node group for each quantity. The default strategy has guardrails to protect you from misconfiguration and launches the new instances first, before terminating the old instances. The minimal strategy re
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStrategy>))]
public sealed class UpdateStrategy : OpenStringEnum<UpdateStrategy>
{
    private UpdateStrategy(string value) : base(value)
    {
    }

    public static readonly UpdateStrategy Default = new("DEFAULT");

    public static readonly UpdateStrategy Minimal = new("MINIMAL");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onMinimal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Minimal => onMinimal(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onMinimal, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Minimal) onMinimal();
        else otherwise(Value);
    }
}
