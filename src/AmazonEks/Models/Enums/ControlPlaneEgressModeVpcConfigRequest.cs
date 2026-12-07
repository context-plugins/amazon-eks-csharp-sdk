using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Specifies the control plane egress routing mode for the cluster. If the cluster is set to AWS_MANAGED, Amazon EKS manages the egress path from the control plane and you don't need to configure NAT gateways or other routing infrastructure for control plane traffic. If the cluster is set to CUSTOMER_ROUTED, you manage the egress path from the control plane in your VPC subnets. You are responsible for ensuring that the control plane can reach required endpoints such as webhook servers and OIDC providers. The default value is AWS_MANAGED. Once set to CUSTOMER_ROUTED, this setting cannot be changed
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ControlPlaneEgressModeVpcConfigRequest>))]
public sealed class ControlPlaneEgressModeVpcConfigRequest : OpenStringEnum<ControlPlaneEgressModeVpcConfigRequest>
{
    private ControlPlaneEgressModeVpcConfigRequest(string value) : base(value)
    {
    }

    public static readonly ControlPlaneEgressModeVpcConfigRequest AwsManaged = new("AWS_MANAGED");

    public static readonly ControlPlaneEgressModeVpcConfigRequest CustomerRouted = new("CUSTOMER_ROUTED");

    public static readonly ControlPlaneEgressModeVpcConfigRequest CustomerIsolated = new("CUSTOMER_ISOLATED");

    public TResult Match<TResult>(Func<TResult> onAwsManaged,
        Func<TResult> onCustomerRouted,
        Func<TResult> onCustomerIsolated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsManaged => onAwsManaged(),
            _ when this == CustomerRouted => onCustomerRouted(),
            _ when this == CustomerIsolated => onCustomerIsolated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsManaged, Action onCustomerRouted, Action onCustomerIsolated, Action<string> otherwise)
    {
        if (this == AwsManaged) onAwsManaged();
        else if (this == CustomerRouted) onCustomerRouted();
        else if (this == CustomerIsolated) onCustomerIsolated();
        else otherwise(Value);
    }
}
