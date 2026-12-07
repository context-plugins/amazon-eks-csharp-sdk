using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The desired authentication mode for the cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationModeUpdateAccessConfigRequest>))]
public sealed class AuthenticationModeUpdateAccessConfigRequest : OpenStringEnum<AuthenticationModeUpdateAccessConfigRequest>
{
    private AuthenticationModeUpdateAccessConfigRequest(string value) : base(value)
    {
    }

    public static readonly AuthenticationModeUpdateAccessConfigRequest Api = new("API");

    public static readonly AuthenticationModeUpdateAccessConfigRequest ApiAndConfigMap = new("API_AND_CONFIG_MAP");

    public static readonly AuthenticationModeUpdateAccessConfigRequest ConfigMap = new("CONFIG_MAP");

    public TResult Match<TResult>(Func<TResult> onApi,
        Func<TResult> onApiAndConfigMap,
        Func<TResult> onConfigMap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Api => onApi(),
            _ when this == ApiAndConfigMap => onApiAndConfigMap(),
            _ when this == ConfigMap => onConfigMap(),
            _ => otherwise(Value)
        };

    public void Match(Action onApi, Action onApiAndConfigMap, Action onConfigMap, Action<string> otherwise)
    {
        if (this == Api) onApi();
        else if (this == ApiAndConfigMap) onApiAndConfigMap();
        else if (this == ConfigMap) onConfigMap();
        else otherwise(Value);
    }
}
