using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The distribution status of the certificate authority: IN_PROGRESS, COMPLETE, FAILED, or DELETING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DistributionStatusCertificateAuthoritySummary>))]
public sealed class DistributionStatusCertificateAuthoritySummary : OpenStringEnum<DistributionStatusCertificateAuthoritySummary>
{
    private DistributionStatusCertificateAuthoritySummary(string value) : base(value)
    {
    }

    public static readonly DistributionStatusCertificateAuthoritySummary InProgress = new("IN_PROGRESS");

    public static readonly DistributionStatusCertificateAuthoritySummary Complete = new("COMPLETE");

    public static readonly DistributionStatusCertificateAuthoritySummary Failed = new("FAILED");

    public static readonly DistributionStatusCertificateAuthoritySummary Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onComplete,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
