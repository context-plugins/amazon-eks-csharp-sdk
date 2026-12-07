using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The cloud provider for the target cluster to connect.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProviderConnectorConfigRequest>))]
public sealed class ProviderConnectorConfigRequest : OpenStringEnum<ProviderConnectorConfigRequest>
{
    private ProviderConnectorConfigRequest(string value) : base(value)
    {
    }

    public static readonly ProviderConnectorConfigRequest EksAnywhere = new("EKS_ANYWHERE");

    public static readonly ProviderConnectorConfigRequest Anthos = new("ANTHOS");

    public static readonly ProviderConnectorConfigRequest Gke = new("GKE");

    public static readonly ProviderConnectorConfigRequest Aks = new("AKS");

    public static readonly ProviderConnectorConfigRequest Openshift = new("OPENSHIFT");

    public static readonly ProviderConnectorConfigRequest Tanzu = new("TANZU");

    public static readonly ProviderConnectorConfigRequest Rancher = new("RANCHER");

    public static readonly ProviderConnectorConfigRequest Ec2 = new("EC2");

    public static readonly ProviderConnectorConfigRequest Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onEksAnywhere,
        Func<TResult> onAnthos,
        Func<TResult> onGke,
        Func<TResult> onAks,
        Func<TResult> onOpenshift,
        Func<TResult> onTanzu,
        Func<TResult> onRancher,
        Func<TResult> onEc2,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EksAnywhere => onEksAnywhere(),
            _ when this == Anthos => onAnthos(),
            _ when this == Gke => onGke(),
            _ when this == Aks => onAks(),
            _ when this == Openshift => onOpenshift(),
            _ when this == Tanzu => onTanzu(),
            _ when this == Rancher => onRancher(),
            _ when this == Ec2 => onEc2(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onEksAnywhere,
        Action onAnthos,
        Action onGke,
        Action onAks,
        Action onOpenshift,
        Action onTanzu,
        Action onRancher,
        Action onEc2,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == EksAnywhere) onEksAnywhere();
        else if (this == Anthos) onAnthos();
        else if (this == Gke) onGke();
        else if (this == Aks) onAks();
        else if (this == Openshift) onOpenshift();
        else if (this == Tanzu) onTanzu();
        else if (this == Rancher) onRancher();
        else if (this == Ec2) onEc2();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
