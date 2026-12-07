using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// A code that describes the type of issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code AccessDenied = new("AccessDenied");

    public static readonly Code InternalFailure = new("InternalFailure");

    public static readonly Code ClusterUnreachable = new("ClusterUnreachable");

    public static readonly Code InsufficientNumberOfReplicas = new("InsufficientNumberOfReplicas");

    public static readonly Code ConfigurationConflict = new("ConfigurationConflict");

    public static readonly Code AdmissionRequestDenied = new("AdmissionRequestDenied");

    public static readonly Code UnsupportedAddonModification = new("UnsupportedAddonModification");

    public static readonly Code K8SResourceNotFound = new("K8sResourceNotFound");

    public static readonly Code AddonSubscriptionNeeded = new("AddonSubscriptionNeeded");

    public static readonly Code AddonPermissionFailure = new("AddonPermissionFailure");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onInternalFailure,
        Func<TResult> onClusterUnreachable,
        Func<TResult> onInsufficientNumberOfReplicas,
        Func<TResult> onConfigurationConflict,
        Func<TResult> onAdmissionRequestDenied,
        Func<TResult> onUnsupportedAddonModification,
        Func<TResult> onK8SResourceNotFound,
        Func<TResult> onAddonSubscriptionNeeded,
        Func<TResult> onAddonPermissionFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == ClusterUnreachable => onClusterUnreachable(),
            _ when this == InsufficientNumberOfReplicas => onInsufficientNumberOfReplicas(),
            _ when this == ConfigurationConflict => onConfigurationConflict(),
            _ when this == AdmissionRequestDenied => onAdmissionRequestDenied(),
            _ when this == UnsupportedAddonModification => onUnsupportedAddonModification(),
            _ when this == K8SResourceNotFound => onK8SResourceNotFound(),
            _ when this == AddonSubscriptionNeeded => onAddonSubscriptionNeeded(),
            _ when this == AddonPermissionFailure => onAddonPermissionFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied,
        Action onInternalFailure,
        Action onClusterUnreachable,
        Action onInsufficientNumberOfReplicas,
        Action onConfigurationConflict,
        Action onAdmissionRequestDenied,
        Action onUnsupportedAddonModification,
        Action onK8SResourceNotFound,
        Action onAddonSubscriptionNeeded,
        Action onAddonPermissionFailure,
        Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == ClusterUnreachable) onClusterUnreachable();
        else if (this == InsufficientNumberOfReplicas) onInsufficientNumberOfReplicas();
        else if (this == ConfigurationConflict) onConfigurationConflict();
        else if (this == AdmissionRequestDenied) onAdmissionRequestDenied();
        else if (this == UnsupportedAddonModification) onUnsupportedAddonModification();
        else if (this == K8SResourceNotFound) onK8SResourceNotFound();
        else if (this == AddonSubscriptionNeeded) onAddonSubscriptionNeeded();
        else if (this == AddonPermissionFailure) onAddonPermissionFailure();
        else otherwise(Value);
    }
}
