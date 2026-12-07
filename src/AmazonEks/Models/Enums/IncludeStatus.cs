using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IncludeStatus>))]
public sealed class IncludeStatus : OpenStringEnum<IncludeStatus>
{
    private IncludeStatus(string value) : base(value)
    {
    }

    public static readonly IncludeStatus Creating = new("CREATING");

    public static readonly IncludeStatus Active = new("ACTIVE");

    public static readonly IncludeStatus Updating = new("UPDATING");

    public static readonly IncludeStatus Expiring = new("EXPIRING");

    public static readonly IncludeStatus Expired = new("EXPIRED");

    public static readonly IncludeStatus Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onExpiring,
        Func<TResult> onExpired,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Expiring => onExpiring(),
            _ when this == Expired => onExpired(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onExpiring,
        Action onExpired,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Expiring) onExpiring();
        else if (this == Expired) onExpired();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
