using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The control plane scaling tier configuration. Available options are standard, tier-xl, tier-2xl, tier-4xl, or tier-8xl. For more information, see EKS Provisioned Control Plane in the Amazon EKS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tier>))]
public sealed class Tier : OpenStringEnum<Tier>
{
    private Tier(string value) : base(value)
    {
    }

    public static readonly Tier Standard = new("standard");

    public static readonly Tier TierXl = new("tier-xl");

    public static readonly Tier Tier2Xl = new("tier-2xl");

    public static readonly Tier Tier4Xl = new("tier-4xl");

    public static readonly Tier Tier8Xl = new("tier-8xl");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onTierXl,
        Func<TResult> onTier2Xl,
        Func<TResult> onTier4Xl,
        Func<TResult> onTier8Xl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == TierXl => onTierXl(),
            _ when this == Tier2Xl => onTier2Xl(),
            _ when this == Tier4Xl => onTier4Xl(),
            _ when this == Tier8Xl => onTier8Xl(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onTierXl,
        Action onTier2Xl,
        Action onTier4Xl,
        Action onTier8Xl,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == TierXl) onTierXl();
        else if (this == Tier2Xl) onTier2Xl();
        else if (this == Tier4Xl) onTier4Xl();
        else if (this == Tier8Xl) onTier8Xl();
        else otherwise(Value);
    }
}
