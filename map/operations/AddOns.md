<!-- Generated file — do not edit; regenerated with the SDK. -->

# AddOns — operations

Accessor: `client.AddOns` · Source: `src/AmazonEks/Api/AddOns.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAddon

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAddon(CreateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateAddonResponse`
- **Result**: `Task<ApiResult<CreateAddonResponse, CreateAddonError>> CreateAddonAsResult(CreateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAddonRequest` | `src/AmazonEks/Requests/AddOns/CreateAddonRequest.cs` |
| `ClustersAddonsRequest` | `src/AmazonEks/Models/ClustersAddonsRequest.cs` |
| `CreateAddonResponse` | `src/AmazonEks/Models/CreateAddonResponse.cs` |
| `CreateAddonError` | `src/AmazonEks/Errors/CreateAddonError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeleteAddon

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAddon(DeleteAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AddonName`
- **Query params (wire ← C#)**: `preserve` ← `Preserve`
- **Returns**: `DeleteAddonResponse`
- **Result**: `Task<ApiResult<DeleteAddonResponse, DeleteAddonError>> DeleteAddonAsResult(DeleteAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAddonRequest` | `src/AmazonEks/Requests/AddOns/DeleteAddonRequest.cs` |
| `DeleteAddonResponse` | `src/AmazonEks/Models/DeleteAddonResponse.cs` |
| `DeleteAddonError` | `src/AmazonEks/Errors/DeleteAddonError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeAddon

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAddon(DescribeAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AddonName`
- **Returns**: `DescribeAddonResponse`
- **Result**: `Task<ApiResult<DescribeAddonResponse, DescribeAddonError>> DescribeAddonAsResult(DescribeAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAddonRequest` | `src/AmazonEks/Requests/AddOns/DescribeAddonRequest.cs` |
| `DescribeAddonResponse` | `src/AmazonEks/Models/DescribeAddonResponse.cs` |
| `DescribeAddonError` | `src/AmazonEks/Errors/DescribeAddonError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeAddonConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAddonConfiguration(DescribeAddonConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AddonName`, `AddonVersion`
- **Query params (wire ← C#)**: `addonName` ← `AddonName`, `addonVersion` ← `AddonVersion`
- **Returns**: `DescribeAddonConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeAddonConfigurationResponse, DescribeAddonConfigurationError>> DescribeAddonConfigurationAsResult(DescribeAddonConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAddonConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAddonConfigurationRequest` | `src/AmazonEks/Requests/AddOns/DescribeAddonConfigurationRequest.cs` |
| `DescribeAddonConfigurationResponse` | `src/AmazonEks/Models/DescribeAddonConfigurationResponse.cs` |
| `DescribeAddonConfigurationError` | `src/AmazonEks/Errors/DescribeAddonConfigurationError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeAddonVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAddonVersions(DescribeAddonVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `kubernetesVersion` ← `KubernetesVersion`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `addonName` ← `AddonName`, `types` ← `Types`, `publishers` ← `Publishers`, `owners` ← `Owners`
- **Returns**: `DescribeAddonVersionsResponse`
- **Result**: `Task<ApiResult<DescribeAddonVersionsResponse, DescribeAddonVersionsError>> DescribeAddonVersionsAsResult(DescribeAddonVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAddonVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAddonVersionsRequest` | `src/AmazonEks/Requests/AddOns/DescribeAddonVersionsRequest.cs` |
| `DescribeAddonVersionsResponse` | `src/AmazonEks/Models/DescribeAddonVersionsResponse.cs` |
| `DescribeAddonVersionsError` | `src/AmazonEks/Errors/DescribeAddonVersionsError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListAddons

- **Auth**: `options.Sigv4`
- **Signature**: `ListAddons(ListAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAddonsResponse`
- **Result**: `Task<ApiResult<ListAddonsResponse, ListAddonsError>> ListAddonsAsResult(ListAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAddonsError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAddonsRequest` | `src/AmazonEks/Requests/AddOns/ListAddonsRequest.cs` |
| `ListAddonsResponse` | `src/AmazonEks/Models/ListAddonsResponse.cs` |
| `ListAddonsError` | `src/AmazonEks/Errors/ListAddonsError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

