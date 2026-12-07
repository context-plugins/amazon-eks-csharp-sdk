using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEks.Core.Extensions;
using AmazonEks.Core.Models;

namespace AmazonEks.Models;

public record RemoteNetworkConfigResponse
{
    /// <summary>
    /// The list of network CIDRs that can contain hybrid nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteNodeNetworks")]
    public IReadOnlyList<RemoteNodeNetwork>? RemoteNodeNetworks { get; init; }

    /// <summary>
    /// The list of network CIDRs that can contain pods that run Kubernetes webhooks on hybrid nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remotePodNetworks")]
    public IReadOnlyList<RemotePodNetwork>? RemotePodNetworks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoteNetworkConfigResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RemoteNodeNetworks.ValueEquals(other.RemoteNodeNetworks)
            && RemotePodNetworks.ValueEquals(other.RemotePodNetworks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RemoteNodeNetworks);
        hash.AddValue(RemotePodNetworks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
