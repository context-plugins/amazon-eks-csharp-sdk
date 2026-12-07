using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The Argo CD role to assign. Valid values are: ADMIN – Full administrative access to Argo CD. EDITOR – Edit access to Argo CD resources. VIEWER – Read-only access to Argo CD resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role Admin = new("ADMIN");

    public static readonly Role Editor = new("EDITOR");

    public static readonly Role Viewer = new("VIEWER");

    public TResult Match<TResult>(Func<TResult> onAdmin,
        Func<TResult> onEditor,
        Func<TResult> onViewer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Admin => onAdmin(),
            _ when this == Editor => onEditor(),
            _ when this == Viewer => onViewer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdmin, Action onEditor, Action onViewer, Action<string> otherwise)
    {
        if (this == Admin) onAdmin();
        else if (this == Editor) onEditor();
        else if (this == Viewer) onViewer();
        else otherwise(Value);
    }
}
