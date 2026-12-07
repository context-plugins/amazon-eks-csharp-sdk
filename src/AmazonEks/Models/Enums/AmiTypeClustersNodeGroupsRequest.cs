using System;
using System.Text.Json.Serialization;
using AmazonEks.Core.Enum;

namespace AmazonEks.Models.Enums;

/// <summary>
/// The AMI type for your node group. If you specify launchTemplate, and your launch template uses a custom AMI, then don't specify amiType, or the node group deployment will fail. If your launch template uses a Windows custom AMI, then add eks:kube-proxy-windows to your Windows nodes rolearn in the aws-auth ConfigMap. For more information about using launch templates with Amazon EKS, see Customizing managed nodes with launch templates in the Amazon EKS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmiTypeClustersNodeGroupsRequest>))]
public sealed class AmiTypeClustersNodeGroupsRequest : OpenStringEnum<AmiTypeClustersNodeGroupsRequest>
{
    private AmiTypeClustersNodeGroupsRequest(string value) : base(value)
    {
    }

    public static readonly AmiTypeClustersNodeGroupsRequest Al2X8664 = new("AL2_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2X8664Gpu = new("AL2_x86_64_GPU");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2Arm64 = new("AL2_ARM_64");

    public static readonly AmiTypeClustersNodeGroupsRequest Custom = new("CUSTOM");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketArm64 = new("BOTTLEROCKET_ARM_64");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketX8664 = new("BOTTLEROCKET_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketArm64Fips = new("BOTTLEROCKET_ARM_64_FIPS");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketX8664Fips = new("BOTTLEROCKET_x86_64_FIPS");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketArm64Nvidia = new("BOTTLEROCKET_ARM_64_NVIDIA");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketX8664Nvidia = new("BOTTLEROCKET_x86_64_NVIDIA");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketArm64NvidiaFips = new(
        "BOTTLEROCKET_ARM_64_NVIDIA_FIPS");

    public static readonly AmiTypeClustersNodeGroupsRequest BottlerocketX8664NvidiaFips = new(
        "BOTTLEROCKET_x86_64_NVIDIA_FIPS");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsCore2019X8664 = new("WINDOWS_CORE_2019_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsFull2019X8664 = new("WINDOWS_FULL_2019_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsCore2022X8664 = new("WINDOWS_CORE_2022_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsFull2022X8664 = new("WINDOWS_FULL_2022_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsCore2025X8664 = new("WINDOWS_CORE_2025_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest WindowsFull2025X8664 = new("WINDOWS_FULL_2025_x86_64");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2023X8664Standard = new("AL2023_x86_64_STANDARD");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2023Arm64Standard = new("AL2023_ARM_64_STANDARD");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2023X8664Neuron = new("AL2023_x86_64_NEURON");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2023X8664Nvidia = new("AL2023_x86_64_NVIDIA");

    public static readonly AmiTypeClustersNodeGroupsRequest Al2023Arm64Nvidia = new("AL2023_ARM_64_NVIDIA");

    public TResult Match<TResult>(Func<TResult> onAl2X8664,
        Func<TResult> onAl2X8664Gpu,
        Func<TResult> onAl2Arm64,
        Func<TResult> onCustom,
        Func<TResult> onBottlerocketArm64,
        Func<TResult> onBottlerocketX8664,
        Func<TResult> onBottlerocketArm64Fips,
        Func<TResult> onBottlerocketX8664Fips,
        Func<TResult> onBottlerocketArm64Nvidia,
        Func<TResult> onBottlerocketX8664Nvidia,
        Func<TResult> onBottlerocketArm64NvidiaFips,
        Func<TResult> onBottlerocketX8664NvidiaFips,
        Func<TResult> onWindowsCore2019X8664,
        Func<TResult> onWindowsFull2019X8664,
        Func<TResult> onWindowsCore2022X8664,
        Func<TResult> onWindowsFull2022X8664,
        Func<TResult> onWindowsCore2025X8664,
        Func<TResult> onWindowsFull2025X8664,
        Func<TResult> onAl2023X8664Standard,
        Func<TResult> onAl2023Arm64Standard,
        Func<TResult> onAl2023X8664Neuron,
        Func<TResult> onAl2023X8664Nvidia,
        Func<TResult> onAl2023Arm64Nvidia,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Al2X8664 => onAl2X8664(),
            _ when this == Al2X8664Gpu => onAl2X8664Gpu(),
            _ when this == Al2Arm64 => onAl2Arm64(),
            _ when this == Custom => onCustom(),
            _ when this == BottlerocketArm64 => onBottlerocketArm64(),
            _ when this == BottlerocketX8664 => onBottlerocketX8664(),
            _ when this == BottlerocketArm64Fips => onBottlerocketArm64Fips(),
            _ when this == BottlerocketX8664Fips => onBottlerocketX8664Fips(),
            _ when this == BottlerocketArm64Nvidia => onBottlerocketArm64Nvidia(),
            _ when this == BottlerocketX8664Nvidia => onBottlerocketX8664Nvidia(),
            _ when this == BottlerocketArm64NvidiaFips => onBottlerocketArm64NvidiaFips(),
            _ when this == BottlerocketX8664NvidiaFips => onBottlerocketX8664NvidiaFips(),
            _ when this == WindowsCore2019X8664 => onWindowsCore2019X8664(),
            _ when this == WindowsFull2019X8664 => onWindowsFull2019X8664(),
            _ when this == WindowsCore2022X8664 => onWindowsCore2022X8664(),
            _ when this == WindowsFull2022X8664 => onWindowsFull2022X8664(),
            _ when this == WindowsCore2025X8664 => onWindowsCore2025X8664(),
            _ when this == WindowsFull2025X8664 => onWindowsFull2025X8664(),
            _ when this == Al2023X8664Standard => onAl2023X8664Standard(),
            _ when this == Al2023Arm64Standard => onAl2023Arm64Standard(),
            _ when this == Al2023X8664Neuron => onAl2023X8664Neuron(),
            _ when this == Al2023X8664Nvidia => onAl2023X8664Nvidia(),
            _ when this == Al2023Arm64Nvidia => onAl2023Arm64Nvidia(),
            _ => otherwise(Value)
        };

    public void Match(Action onAl2X8664,
        Action onAl2X8664Gpu,
        Action onAl2Arm64,
        Action onCustom,
        Action onBottlerocketArm64,
        Action onBottlerocketX8664,
        Action onBottlerocketArm64Fips,
        Action onBottlerocketX8664Fips,
        Action onBottlerocketArm64Nvidia,
        Action onBottlerocketX8664Nvidia,
        Action onBottlerocketArm64NvidiaFips,
        Action onBottlerocketX8664NvidiaFips,
        Action onWindowsCore2019X8664,
        Action onWindowsFull2019X8664,
        Action onWindowsCore2022X8664,
        Action onWindowsFull2022X8664,
        Action onWindowsCore2025X8664,
        Action onWindowsFull2025X8664,
        Action onAl2023X8664Standard,
        Action onAl2023Arm64Standard,
        Action onAl2023X8664Neuron,
        Action onAl2023X8664Nvidia,
        Action onAl2023Arm64Nvidia,
        Action<string> otherwise)
    {
        if (this == Al2X8664) onAl2X8664();
        else if (this == Al2X8664Gpu) onAl2X8664Gpu();
        else if (this == Al2Arm64) onAl2Arm64();
        else if (this == Custom) onCustom();
        else if (this == BottlerocketArm64) onBottlerocketArm64();
        else if (this == BottlerocketX8664) onBottlerocketX8664();
        else if (this == BottlerocketArm64Fips) onBottlerocketArm64Fips();
        else if (this == BottlerocketX8664Fips) onBottlerocketX8664Fips();
        else if (this == BottlerocketArm64Nvidia) onBottlerocketArm64Nvidia();
        else if (this == BottlerocketX8664Nvidia) onBottlerocketX8664Nvidia();
        else if (this == BottlerocketArm64NvidiaFips) onBottlerocketArm64NvidiaFips();
        else if (this == BottlerocketX8664NvidiaFips) onBottlerocketX8664NvidiaFips();
        else if (this == WindowsCore2019X8664) onWindowsCore2019X8664();
        else if (this == WindowsFull2019X8664) onWindowsFull2019X8664();
        else if (this == WindowsCore2022X8664) onWindowsCore2022X8664();
        else if (this == WindowsFull2022X8664) onWindowsFull2022X8664();
        else if (this == WindowsCore2025X8664) onWindowsCore2025X8664();
        else if (this == WindowsFull2025X8664) onWindowsFull2025X8664();
        else if (this == Al2023X8664Standard) onAl2023X8664Standard();
        else if (this == Al2023Arm64Standard) onAl2023Arm64Standard();
        else if (this == Al2023X8664Neuron) onAl2023X8664Neuron();
        else if (this == Al2023X8664Nvidia) onAl2023X8664Nvidia();
        else if (this == Al2023Arm64Nvidia) onAl2023Arm64Nvidia();
        else otherwise(Value);
    }
}
