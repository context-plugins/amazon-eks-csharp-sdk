using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The desired authentication mode for the cluster. If you create a cluster by using the EKS API, Amazon Web Services SDKs, or CloudFormation, the default is CONFIG_MAP. If you create the cluster by using the Amazon Web Services Management Console, the default value is API_AND_CONFIG_MAP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationModeCreateAccessConfigRequest>))]
public sealed class AuthenticationModeCreateAccessConfigRequest : OpenStringEnum<AuthenticationModeCreateAccessConfigRequest>
{
    private AuthenticationModeCreateAccessConfigRequest(string value) : base(value)
    {
    }

    public static readonly AuthenticationModeCreateAccessConfigRequest Api = new("API");

    public static readonly AuthenticationModeCreateAccessConfigRequest ApiAndConfigMap = new("API_AND_CONFIG_MAP");

    public static readonly AuthenticationModeCreateAccessConfigRequest ConfigMap = new("CONFIG_MAP");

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
