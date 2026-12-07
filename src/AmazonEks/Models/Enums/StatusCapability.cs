using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The current status of the capability. Valid values include: CREATING – The capability is being created. ACTIVE – The capability is running and available. UPDATING – The capability is being updated. DELETING – The capability is being deleted. CREATE_FAILED – The capability creation failed. UPDATE_FAILED – The capability update failed. DELETE_FAILED – The capability deletion failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCapability>))]
public sealed class StatusCapability : OpenStringEnum<StatusCapability>
{
    private StatusCapability(string value) : base(value)
    {
    }

    public static readonly StatusCapability Creating = new("CREATING");

    public static readonly StatusCapability CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCapability Updating = new("UPDATING");

    public static readonly StatusCapability Deleting = new("DELETING");

    public static readonly StatusCapability DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusCapability Active = new("ACTIVE");

    public static readonly StatusCapability Degraded = new("DEGRADED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<TResult> onActive,
        Func<TResult> onDegraded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Active => onActive(),
            _ when this == Degraded => onDegraded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onDeleting,
        Action onDeleteFailed,
        Action onActive,
        Action onDegraded,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Active) onActive();
        else if (this == Degraded) onDegraded();
        else otherwise(Value);
    }
}
