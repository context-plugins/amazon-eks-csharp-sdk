using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Specify which IP family is used to assign Kubernetes pod and service IP addresses. If you don't specify a value, ipv4 is used by default. You can only specify an IP family when you create a cluster and can't change this value once the cluster is created. If you specify ipv6, the VPC and subnets that you specify for cluster creation must have both IPv4 and IPv6 CIDR blocks assigned to them. You can't specify ipv6 for clusters in China Regions. You can only specify ipv6 for 1.21 and later clusters that use version 1.10.1 or later of the Amazon VPC CNI add-on. If you specify ipv6, then ensure tha
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpFamilyKubernetesNetworkConfigRequest>))]
public sealed class IpFamilyKubernetesNetworkConfigRequest : OpenStringEnum<IpFamilyKubernetesNetworkConfigRequest>
{
    private IpFamilyKubernetesNetworkConfigRequest(string value) : base(value)
    {
    }

    public static readonly IpFamilyKubernetesNetworkConfigRequest Ipv4 = new("ipv4");

    public static readonly IpFamilyKubernetesNetworkConfigRequest Ipv6 = new("ipv6");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onIpv6, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}
