using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The status of the add-on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Creating = new("CREATING");

    public static readonly Status Active = new("ACTIVE");

    public static readonly Status CreateFailed = new("CREATE_FAILED");

    public static readonly Status Updating = new("UPDATING");

    public static readonly Status Deleting = new("DELETING");

    public static readonly Status DeleteFailed = new("DELETE_FAILED");

    public static readonly Status Degraded = new("DEGRADED");

    public static readonly Status UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onDegraded,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Degraded => onDegraded(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onCreateFailed,
        Action onUpdating,
        Action onDeleting,
        Action onDeleteFailed,
        Action onDegraded,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Degraded) onDegraded();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
