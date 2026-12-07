using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategoryInsightsFilter>))]
public sealed class CategoryInsightsFilter : OpenStringEnum<CategoryInsightsFilter>
{
    private CategoryInsightsFilter(string value) : base(value)
    {
    }

    public static readonly CategoryInsightsFilter UpgradeReadiness = new("UPGRADE_READINESS");

    public static readonly CategoryInsightsFilter Misconfiguration = new("MISCONFIGURATION");

    public static readonly CategoryInsightsFilter RollbackReadiness = new("ROLLBACK_READINESS");

    public TResult Match<TResult>(Func<TResult> onUpgradeReadiness,
        Func<TResult> onMisconfiguration,
        Func<TResult> onRollbackReadiness,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpgradeReadiness => onUpgradeReadiness(),
            _ when this == Misconfiguration => onMisconfiguration(),
            _ when this == RollbackReadiness => onRollbackReadiness(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpgradeReadiness,
        Action onMisconfiguration,
        Action onRollbackReadiness,
        Action<string> otherwise)
    {
        if (this == UpgradeReadiness) onUpgradeReadiness();
        else if (this == Misconfiguration) onMisconfiguration();
        else if (this == RollbackReadiness) onRollbackReadiness();
        else otherwise(Value);
    }
}
