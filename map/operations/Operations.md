<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEks/Api/Operations.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateCertificateAuthority(ActivateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CertificateAuthorityId`
- **Returns**: `ActivateCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<ActivateCertificateAuthorityResponse, ActivateCertificateAuthorityError>> ActivateCertificateAuthorityAsResult(ActivateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ActivateCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateCertificateAuthorityRequest` | `src/AmazonEks/Requests/Operations/ActivateCertificateAuthorityRequest.cs` |
| `ClustersCertificateAuthoritiesActivateRequest` | `src/AmazonEks/Models/ClustersCertificateAuthoritiesActivateRequest.cs` |
| `ActivateCertificateAuthorityResponse` | `src/AmazonEks/Models/ActivateCertificateAuthorityResponse.cs` |
| `ActivateCertificateAuthorityError` | `src/AmazonEks/Errors/ActivateCertificateAuthorityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### AssociateEncryptionConfig

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateEncryptionConfig(AssociateEncryptionConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `AssociateEncryptionConfigResponse`
- **Result**: `Task<ApiResult<AssociateEncryptionConfigResponse, AssociateEncryptionConfigError>> AssociateEncryptionConfigAsResult(AssociateEncryptionConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateEncryptionConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateEncryptionConfigRequest` | `src/AmazonEks/Requests/Operations/AssociateEncryptionConfigRequest.cs` |
| `ClustersEncryptionConfigAssociateRequest` | `src/AmazonEks/Models/ClustersEncryptionConfigAssociateRequest.cs` |
| `AssociateEncryptionConfigResponse` | `src/AmazonEks/Models/AssociateEncryptionConfigResponse.cs` |
| `AssociateEncryptionConfigError` | `src/AmazonEks/Errors/AssociateEncryptionConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### AssumeRoleForPodIdentity

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssumeRoleForPodIdentity(AssumeRoleForPodIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `AssumeRoleForPodIdentityResponse`
- **Result**: `Task<ApiResult<AssumeRoleForPodIdentityResponse, AssumeRoleForPodIdentityError>> AssumeRoleForPodIdentityAsResult(AssumeRoleForPodIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeRoleForPodIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetEksAuthAccessDeniedException([NotNullWhen(true)] out EksAuthAccessDeniedException? value)` [400] · `TryGetEksAuthResourceNotFoundException([NotNullWhen(true)] out EksAuthResourceNotFoundException? value)` [404] · `TryGetEksAuthThrottlingException([NotNullWhen(true)] out EksAuthThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetEksAuthServiceUnavailableException([NotNullWhen(true)] out EksAuthServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeRoleForPodIdentityRequest` | `src/AmazonEks/Requests/Operations/AssumeRoleForPodIdentityRequest.cs` |
| `ClustersAssumeRoleForPodIdentityRequest` | `src/AmazonEks/Models/ClustersAssumeRoleForPodIdentityRequest.cs` |
| `AssumeRoleForPodIdentityResponse` | `src/AmazonEks/Models/AssumeRoleForPodIdentityResponse.cs` |
| `AssumeRoleForPodIdentityError` | `src/AmazonEks/Errors/AssumeRoleForPodIdentityError.cs` |
| `EksAuthAccessDeniedException` | `src/AmazonEks/Models/EksAuthAccessDeniedException.cs` |
| `EksAuthResourceNotFoundException` | `src/AmazonEks/Models/EksAuthResourceNotFoundException.cs` |
| `EksAuthThrottlingException` | `src/AmazonEks/Models/EksAuthThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEks/Models/InternalServerException.cs` |
| `EksAuthServiceUnavailableException` | `src/AmazonEks/Models/EksAuthServiceUnavailableException.cs` |

### CancelUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `CancelUpdate(CancelUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `UpdateId`
- **Returns**: `CancelUpdateResponse`
- **Result**: `Task<ApiResult<CancelUpdateResponse, CancelUpdateError>> CancelUpdateAsResult(CancelUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelUpdateRequest` | `src/AmazonEks/Requests/Operations/CancelUpdateRequest.cs` |
| `ClustersUpdatesCancelUpdateRequest` | `src/AmazonEks/Models/ClustersUpdatesCancelUpdateRequest.cs` |
| `CancelUpdateResponse` | `src/AmazonEks/Models/CancelUpdateResponse.cs` |
| `CancelUpdateError` | `src/AmazonEks/Errors/CancelUpdateError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeregisterCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterCluster(DeregisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeregisterClusterResponse`
- **Result**: `Task<ApiResult<DeregisterClusterResponse, DeregisterClusterError>> DeregisterClusterAsResult(DeregisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterClusterRequest` | `src/AmazonEks/Requests/Operations/DeregisterClusterRequest.cs` |
| `DeregisterClusterResponse` | `src/AmazonEks/Models/DeregisterClusterResponse.cs` |
| `DeregisterClusterError` | `src/AmazonEks/Errors/DeregisterClusterError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DescribeClusterVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusterVersions(DescribeClusterVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterType` ← `ClusterType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `defaultOnly` ← `DefaultOnly`, `includeAll` ← `IncludeAll`, `clusterVersions` ← `ClusterVersions`, `status` ← `Status`, `versionStatus` ← `VersionStatus`
- **Returns**: `DescribeClusterVersionsResponse`
- **Result**: `Task<ApiResult<DescribeClusterVersionsResponse, DescribeClusterVersionsError>> DescribeClusterVersionsAsResult(DescribeClusterVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterVersionsRequest` | `src/AmazonEks/Requests/Operations/DescribeClusterVersionsRequest.cs` |
| `StatusDescribeClusterVersions` | `src/AmazonEks/Models/Enums/StatusDescribeClusterVersions.cs` |
| `VersionStatusDescribeClusterVersions` | `src/AmazonEks/Models/Enums/VersionStatusDescribeClusterVersions.cs` |
| `DescribeClusterVersionsResponse` | `src/AmazonEks/Models/DescribeClusterVersionsResponse.cs` |
| `DescribeClusterVersionsError` | `src/AmazonEks/Errors/DescribeClusterVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeInsight

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInsight(DescribeInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `Id`
- **Returns**: `DescribeInsightResponse`
- **Result**: `Task<ApiResult<DescribeInsightResponse, DescribeInsightError>> DescribeInsightAsResult(DescribeInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInsightError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInsightRequest` | `src/AmazonEks/Requests/Operations/DescribeInsightRequest.cs` |
| `DescribeInsightResponse` | `src/AmazonEks/Models/DescribeInsightResponse.cs` |
| `DescribeInsightError` | `src/AmazonEks/Errors/DescribeInsightError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeInsightsRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInsightsRefresh(DescribeInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `DescribeInsightsRefreshResponse`
- **Result**: `Task<ApiResult<DescribeInsightsRefreshResponse, DescribeInsightsRefreshError>> DescribeInsightsRefreshAsResult(DescribeInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInsightsRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInsightsRefreshRequest` | `src/AmazonEks/Requests/Operations/DescribeInsightsRefreshRequest.cs` |
| `DescribeInsightsRefreshResponse` | `src/AmazonEks/Models/DescribeInsightsRefreshResponse.cs` |
| `DescribeInsightsRefreshError` | `src/AmazonEks/Errors/DescribeInsightsRefreshError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListInsights

- **Auth**: `options.Sigv4`
- **Signature**: `ListInsights(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `ListInsightsResponse`
- **Result**: `Task<ApiResult<ListInsightsResponse, ListInsightsError>> ListInsightsAsResult(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInsightsRequest` | `src/AmazonEks/Requests/Operations/ListInsightsRequest.cs` |
| `ClustersInsightsRequest` | `src/AmazonEks/Models/ClustersInsightsRequest.cs` |
| `ListInsightsResponse` | `src/AmazonEks/Models/ListInsightsResponse.cs` |
| `ListInsightsError` | `src/AmazonEks/Errors/ListInsightsError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### RegisterCluster

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCluster(RegisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterClusterResponse`
- **Result**: `Task<ApiResult<RegisterClusterResponse, RegisterClusterError>> RegisterClusterAsResult(RegisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetResourcePropagationDelayException([NotNullWhen(true)] out ResourcePropagationDelayException? value)` [428] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterClusterRequest` | `src/AmazonEks/Requests/Operations/RegisterClusterRequest.cs` |
| `ClusterRegistrationsRequest` | `src/AmazonEks/Models/ClusterRegistrationsRequest.cs` |
| `RegisterClusterResponse` | `src/AmazonEks/Models/RegisterClusterResponse.cs` |
| `RegisterClusterError` | `src/AmazonEks/Errors/RegisterClusterError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ResourcePropagationDelayException` | `src/AmazonEks/Models/ResourcePropagationDelayException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### StartInsightsRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `StartInsightsRefresh(StartInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `StartInsightsRefreshResponse`
- **Result**: `Task<ApiResult<StartInsightsRefreshResponse, StartInsightsRefreshError>> StartInsightsRefreshAsResult(StartInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartInsightsRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartInsightsRefreshRequest` | `src/AmazonEks/Requests/Operations/StartInsightsRefreshRequest.cs` |
| `StartInsightsRefreshResponse` | `src/AmazonEks/Models/StartInsightsRefreshResponse.cs` |
| `StartInsightsRefreshError` | `src/AmazonEks/Errors/StartInsightsRefreshError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateAddon

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAddon(UpdateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AddonName`
- **Returns**: `UpdateAddonResponse`
- **Result**: `Task<ApiResult<UpdateAddonResponse, UpdateAddonError>> UpdateAddonAsResult(UpdateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAddonRequest` | `src/AmazonEks/Requests/Operations/UpdateAddonRequest.cs` |
| `ClustersAddonsUpdateRequest` | `src/AmazonEks/Models/ClustersAddonsUpdateRequest.cs` |
| `UpdateAddonResponse` | `src/AmazonEks/Models/UpdateAddonResponse.cs` |
| `UpdateAddonError` | `src/AmazonEks/Errors/UpdateAddonError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateClusterConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterConfig(UpdateClusterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateClusterConfigResponse`
- **Result**: `Task<ApiResult<UpdateClusterConfigResponse, UpdateClusterConfigError>> UpdateClusterConfigAsResult(UpdateClusterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterConfigRequest` | `src/AmazonEks/Requests/Operations/UpdateClusterConfigRequest.cs` |
| `ClustersUpdateConfigRequest` | `src/AmazonEks/Models/ClustersUpdateConfigRequest.cs` |
| `UpdateClusterConfigResponse` | `src/AmazonEks/Models/UpdateClusterConfigResponse.cs` |
| `UpdateClusterConfigError` | `src/AmazonEks/Errors/UpdateClusterConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateNodegroupConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNodegroupConfig(UpdateNodegroupConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `NodegroupName`
- **Returns**: `UpdateNodegroupConfigResponse`
- **Result**: `Task<ApiResult<UpdateNodegroupConfigResponse, UpdateNodegroupConfigError>> UpdateNodegroupConfigAsResult(UpdateNodegroupConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNodegroupConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNodegroupConfigRequest` | `src/AmazonEks/Requests/Operations/UpdateNodegroupConfigRequest.cs` |
| `ClustersNodeGroupsUpdateConfigRequest` | `src/AmazonEks/Models/ClustersNodeGroupsUpdateConfigRequest.cs` |
| `UpdateNodegroupConfigResponse` | `src/AmazonEks/Models/UpdateNodegroupConfigResponse.cs` |
| `UpdateNodegroupConfigError` | `src/AmazonEks/Errors/UpdateNodegroupConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateNodegroupVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNodegroupVersion(UpdateNodegroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `NodegroupName`
- **Returns**: `UpdateNodegroupVersionResponse`
- **Result**: `Task<ApiResult<UpdateNodegroupVersionResponse, UpdateNodegroupVersionError>> UpdateNodegroupVersionAsResult(UpdateNodegroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNodegroupVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNodegroupVersionRequest` | `src/AmazonEks/Requests/Operations/UpdateNodegroupVersionRequest.cs` |
| `ClustersNodeGroupsUpdateVersionRequest` | `src/AmazonEks/Models/ClustersNodeGroupsUpdateVersionRequest.cs` |
| `UpdateNodegroupVersionResponse` | `src/AmazonEks/Models/UpdateNodegroupVersionResponse.cs` |
| `UpdateNodegroupVersionError` | `src/AmazonEks/Errors/UpdateNodegroupVersionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

