using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The type of capability to create. Valid values are: ACK – Amazon Web Services Controllers for Kubernetes (ACK), which lets you manage resources directly from Kubernetes. ARGOCD – Argo CD for GitOps-based continuous delivery. KRO – Kube Resource Orchestrator (KRO) for composing and managing custom Kubernetes resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeClustersCapabilitiesRequest>))]
public sealed class TypeClustersCapabilitiesRequest : OpenStringEnum<TypeClustersCapabilitiesRequest>
{
    private TypeClustersCapabilitiesRequest(string value) : base(value)
    {
    }

    public static readonly TypeClustersCapabilitiesRequest Ack = new("ACK");

    public static readonly TypeClustersCapabilitiesRequest Kro = new("KRO");

    public static readonly TypeClustersCapabilitiesRequest Argocd = new("ARGOCD");

    public TResult Match<TResult>(Func<TResult> onAck,
        Func<TResult> onKro,
        Func<TResult> onArgocd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ack => onAck(),
            _ when this == Kro => onKro(),
            _ when this == Argocd => onArgocd(),
            _ => otherwise(Value)
        };

    public void Match(Action onAck, Action onKro, Action onArgocd, Action<string> otherwise)
    {
        if (this == Ack) onAck();
        else if (this == Kro) onKro();
        else if (this == Argocd) onArgocd();
        else otherwise(Value);
    }
}
