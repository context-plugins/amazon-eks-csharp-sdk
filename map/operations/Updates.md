<!-- Generated file — do not edit; regenerated with the SDK. -->

# Updates — operations

Accessor: `client.Updates` · Source: `src/AmazonEks/Api/Updates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeUpdate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUpdate(DescribeUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `UpdateId`
- **Query params (wire ← C#)**: `nodegroupName` ← `NodegroupName`, `addonName` ← `AddonName`, `capabilityName` ← `CapabilityName`
- **Returns**: `DescribeUpdateResponse`
- **Result**: `Task<ApiResult<DescribeUpdateResponse, DescribeUpdateError>> DescribeUpdateAsResult(DescribeUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUpdateRequest` | `src/AmazonEks/Requests/Updates/DescribeUpdateRequest.cs` |
| `DescribeUpdateResponse` | `src/AmazonEks/Models/DescribeUpdateResponse.cs` |
| `DescribeUpdateError` | `src/AmazonEks/Errors/DescribeUpdateError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListUpdates

- **Auth**: `options.Sigv4`
- **Signature**: `ListUpdates(ListUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `nodegroupName` ← `NodegroupName`, `addonName` ← `AddonName`, `capabilityName` ← `CapabilityName`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListUpdatesResponse`
- **Result**: `Task<ApiResult<ListUpdatesResponse, ListUpdatesError>> ListUpdatesAsResult(ListUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUpdatesRequest` | `src/AmazonEks/Requests/Updates/ListUpdatesRequest.cs` |
| `ListUpdatesResponse` | `src/AmazonEks/Models/ListUpdatesResponse.cs` |
| `ListUpdatesError` | `src/AmazonEks/Errors/ListUpdatesError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateAddon2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAddon2(UpdateAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AddonName`
- **Returns**: `UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi`
- **Result**: `Task<ApiResult<UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi, UpdateAddon2Error>> UpdateAddon2AsResult(UpdateAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAddon2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAddon2Request` | `src/AmazonEks/Requests/Updates/UpdateAddon2Request.cs` |
| `ClustersAddonsUpdateRequest` | `src/AmazonEks/Models/ClustersAddonsUpdateRequest.cs` |
| `UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi` | `src/AmazonEks/Models/UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi.cs` |
| `UpdateAddon2Error` | `src/AmazonEks/Errors/UpdateAddon2Error.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateClusterVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterVersion(UpdateClusterVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateClusterVersionResponse`
- **Result**: `Task<ApiResult<UpdateClusterVersionResponse, UpdateClusterVersionError>> UpdateClusterVersionAsResult(UpdateClusterVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterVersionRequest` | `src/AmazonEks/Requests/Updates/UpdateClusterVersionRequest.cs` |
| `ClustersUpdatesRequest` | `src/AmazonEks/Models/ClustersUpdatesRequest.cs` |
| `UpdateClusterVersionResponse` | `src/AmazonEks/Models/UpdateClusterVersionResponse.cs` |
| `UpdateClusterVersionError` | `src/AmazonEks/Errors/UpdateClusterVersionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

