<!-- Generated file — do not edit; regenerated with the SDK. -->

# IdentityProviderConfigs — operations

Accessor: `client.IdentityProviderConfigs` · Source: `src/AmazonEks/Api/IdentityProviderConfigs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateIdentityProviderConfig

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateIdentityProviderConfig(AssociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `AssociateIdentityProviderConfigResponse`
- **Result**: `Task<ApiResult<AssociateIdentityProviderConfigResponse, AssociateIdentityProviderConfigError>> AssociateIdentityProviderConfigAsResult(AssociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateIdentityProviderConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateIdentityProviderConfigRequest` | `src/AmazonEks/Requests/IdentityProviderConfigs/AssociateIdentityProviderConfigRequest.cs` |
| `ClustersIdentityProviderConfigsAssociateRequest` | `src/AmazonEks/Models/ClustersIdentityProviderConfigsAssociateRequest.cs` |
| `AssociateIdentityProviderConfigResponse` | `src/AmazonEks/Models/AssociateIdentityProviderConfigResponse.cs` |
| `AssociateIdentityProviderConfigError` | `src/AmazonEks/Errors/AssociateIdentityProviderConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeIdentityProviderConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityProviderConfig(DescribeIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `DescribeIdentityProviderConfigResponse`
- **Result**: `Task<ApiResult<DescribeIdentityProviderConfigResponse, DescribeIdentityProviderConfigError>> DescribeIdentityProviderConfigAsResult(DescribeIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeIdentityProviderConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityProviderConfigRequest` | `src/AmazonEks/Requests/IdentityProviderConfigs/DescribeIdentityProviderConfigRequest.cs` |
| `ClustersIdentityProviderConfigsDescribeRequest` | `src/AmazonEks/Models/ClustersIdentityProviderConfigsDescribeRequest.cs` |
| `DescribeIdentityProviderConfigResponse` | `src/AmazonEks/Models/DescribeIdentityProviderConfigResponse.cs` |
| `DescribeIdentityProviderConfigError` | `src/AmazonEks/Errors/DescribeIdentityProviderConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DisassociateIdentityProviderConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateIdentityProviderConfig(DisassociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `DisassociateIdentityProviderConfigResponse`
- **Result**: `Task<ApiResult<DisassociateIdentityProviderConfigResponse, DisassociateIdentityProviderConfigError>> DisassociateIdentityProviderConfigAsResult(DisassociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateIdentityProviderConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateIdentityProviderConfigRequest` | `src/AmazonEks/Requests/IdentityProviderConfigs/DisassociateIdentityProviderConfigRequest.cs` |
| `ClustersIdentityProviderConfigsDisassociateRequest` | `src/AmazonEks/Models/ClustersIdentityProviderConfigsDisassociateRequest.cs` |
| `DisassociateIdentityProviderConfigResponse` | `src/AmazonEks/Models/DisassociateIdentityProviderConfigResponse.cs` |
| `DisassociateIdentityProviderConfigError` | `src/AmazonEks/Errors/DisassociateIdentityProviderConfigError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ThrottlingException` | `src/AmazonEks/Models/ThrottlingException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListIdentityProviderConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityProviderConfigs(ListIdentityProviderConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListIdentityProviderConfigsResponse`
- **Result**: `Task<ApiResult<ListIdentityProviderConfigsResponse, ListIdentityProviderConfigsError>> ListIdentityProviderConfigsAsResult(ListIdentityProviderConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdentityProviderConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityProviderConfigsRequest` | `src/AmazonEks/Requests/IdentityProviderConfigs/ListIdentityProviderConfigsRequest.cs` |
| `ListIdentityProviderConfigsResponse` | `src/AmazonEks/Models/ListIdentityProviderConfigsResponse.cs` |
| `ListIdentityProviderConfigsError` | `src/AmazonEks/Errors/ListIdentityProviderConfigsError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

