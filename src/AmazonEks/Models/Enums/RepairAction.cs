using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// Specify the repair action to take for nodes when all of the specified conditions are met.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RepairAction>))]
public sealed class RepairAction : OpenStringEnum<RepairAction>
{
    private RepairAction(string value) : base(value)
    {
    }

    public static readonly RepairAction Replace = new("Replace");

    public static readonly RepairAction Reboot = new("Reboot");

    public static readonly RepairAction NoAction = new("NoAction");

    public TResult Match<TResult>(Func<TResult> onReplace,
        Func<TResult> onReboot,
        Func<TResult> onNoAction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replace => onReplace(),
            _ when this == Reboot => onReboot(),
            _ when this == NoAction => onNoAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplace, Action onReboot, Action onNoAction, Action<string> otherwise)
    {
        if (this == Replace) onReplace();
        else if (this == Reboot) onReboot();
        else if (this == NoAction) onNoAction();
        else otherwise(Value);
    }
}
