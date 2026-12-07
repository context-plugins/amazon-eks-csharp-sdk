using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The type of licenses included in the subscription. Valid value is CLUSTER. With the CLUSTER license type, each license covers support for a single EKS Anywhere cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseType>))]
public sealed class LicenseType : OpenStringEnum<LicenseType>
{
    private LicenseType(string value) : base(value)
    {
    }

    public static readonly LicenseType Cluster = new("Cluster");

    public TResult Match<TResult>(Func<TResult> onCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cluster => onCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onCluster, Action<string> otherwise)
    {
        if (this == Cluster) onCluster();
        else otherwise(Value);
    }
}
