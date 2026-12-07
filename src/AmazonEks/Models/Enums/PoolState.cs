using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The desired state for warm pool instances. Default: Stopped. Valid values are Stopped (most cost-effective with EBS storage costs only), Running (fastest transition time with full EC2 costs), and Hibernated (balance between cost and speed, only supported on specific instance types). Warm pool instances in the Hibernated state are not supported with Bottlerocket AMIs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PoolState>))]
public sealed class PoolState : OpenStringEnum<PoolState>
{
    private PoolState(string value) : base(value)
    {
    }

    public static readonly PoolState Stopped = new("STOPPED");

    public static readonly PoolState Running = new("RUNNING");

    public static readonly PoolState Hibernated = new("HIBERNATED");

    public TResult Match<TResult>(Func<TResult> onStopped,
        Func<TResult> onRunning,
        Func<TResult> onHibernated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stopped => onStopped(),
            _ when this == Running => onRunning(),
            _ when this == Hibernated => onHibernated(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopped, Action onRunning, Action onHibernated, Action<string> otherwise)
    {
        if (this == Stopped) onStopped();
        else if (this == Running) onRunning();
        else if (this == Hibernated) onHibernated();
        else otherwise(Value);
    }
}
