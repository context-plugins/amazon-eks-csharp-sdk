using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current control plane egress routing mode for the cluster. If the cluster is set to AWS_MANAGED, Amazon EKS manages the egress path from the control plane. If the cluster is set to CUSTOMER_ROUTED, you manage the egress path from the control plane in your VPC subnets. Learn more about control plane egress routing in the Amazon EKS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ControlPlaneEgressMode>))]
public sealed class ControlPlaneEgressMode : OpenStringEnum<ControlPlaneEgressMode>
{
    private ControlPlaneEgressMode(string value) : base(value)
    {
    }

    public static readonly ControlPlaneEgressMode AwsManaged = new("AWS_MANAGED");

    public static readonly ControlPlaneEgressMode CustomerRouted = new("CUSTOMER_ROUTED");

    public static readonly ControlPlaneEgressMode CustomerIsolated = new("CUSTOMER_ISOLATED");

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
