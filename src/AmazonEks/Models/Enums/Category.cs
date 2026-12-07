using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The category of the insight.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category UpgradeReadiness = new("UPGRADE_READINESS");

    public static readonly Category Misconfiguration = new("MISCONFIGURATION");

    public static readonly Category RollbackReadiness = new("ROLLBACK_READINESS");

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
