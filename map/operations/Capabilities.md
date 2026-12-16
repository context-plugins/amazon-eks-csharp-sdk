<!-- Generated file — do not edit; regenerated with the SDK. -->

# Capabilities — operations

Accessor: `client.Capabilities` · Source: `src/AmazonEks/Api/Capabilities.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCapability

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapability(CreateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateCapabilityResponse`
- **Result**: `Task<ApiResult<CreateCapabilityResponse, CreateCapabilityError>> CreateCapabilityAsResult(CreateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCapabilityRequest` | `src/AmazonEks/Requests/Capabilities/CreateCapabilityRequest.cs` |
| `ClustersCapabilitiesRequest` | `src/AmazonEks/Models/ClustersCapabilitiesRequest.cs` |
| `CreateCapabilityResponse` | `src/AmazonEks/Models/CreateCapabilityResponse.cs` |
| `CreateCapabilityError` | `src/AmazonEks/Errors/CreateCapabilityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeleteCapability

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCapability(DeleteCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CapabilityName`
- **Returns**: `DeleteCapabilityResponse`
- **Result**: `Task<ApiResult<DeleteCapabilityResponse, DeleteCapabilityError>> DeleteCapabilityAsResult(DeleteCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCapabilityRequest` | `src/AmazonEks/Requests/Capabilities/DeleteCapabilityRequest.cs` |
| `DeleteCapabilityResponse` | `src/AmazonEks/Models/DeleteCapabilityResponse.cs` |
| `DeleteCapabilityError` | `src/AmazonEks/Errors/DeleteCapabilityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeCapability

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCapability(DescribeCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CapabilityName`
- **Returns**: `DescribeCapabilityResponse`
- **Result**: `Task<ApiResult<DescribeCapabilityResponse, DescribeCapabilityError>> DescribeCapabilityAsResult(DescribeCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCapabilityRequest` | `src/AmazonEks/Requests/Capabilities/DescribeCapabilityRequest.cs` |
| `DescribeCapabilityResponse` | `src/AmazonEks/Models/DescribeCapabilityResponse.cs` |
| `DescribeCapabilityError` | `src/AmazonEks/Errors/DescribeCapabilityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListCapabilities

- **Auth**: `options.Sigv4`
- **Signature**: `ListCapabilities(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCapabilitiesResponse`
- **Result**: `Task<ApiResult<ListCapabilitiesResponse, ListCapabilitiesError>> ListCapabilitiesAsResult(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCapabilitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCapabilitiesRequest` | `src/AmazonEks/Requests/Capabilities/ListCapabilitiesRequest.cs` |
| `ListCapabilitiesResponse` | `src/AmazonEks/Models/ListCapabilitiesResponse.cs` |
| `ListCapabilitiesError` | `src/AmazonEks/Errors/ListCapabilitiesError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateCapability

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCapability(UpdateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CapabilityName`
- **Returns**: `UpdateCapabilityResponse`
- **Result**: `Task<ApiResult<UpdateCapabilityResponse, UpdateCapabilityError>> UpdateCapabilityAsResult(UpdateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCapabilityRequest` | `src/AmazonEks/Requests/Capabilities/UpdateCapabilityRequest.cs` |
| `ClustersCapabilitiesRequestUpdateCapability` | `src/AmazonEks/Models/ClustersCapabilitiesRequestUpdateCapability.cs` |
| `UpdateCapabilityResponse` | `src/AmazonEks/Models/UpdateCapabilityResponse.cs` |
| `UpdateCapabilityError` | `src/AmazonEks/Errors/UpdateCapabilityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `AccessDeniedException` | `src/AmazonEks/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

