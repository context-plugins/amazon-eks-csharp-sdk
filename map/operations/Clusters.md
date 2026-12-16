<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clusters — operations

Accessor: `client.Clusters` · Source: `src/AmazonEks/Api/Clusters.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterResponse`
- **Result**: `Task<ApiResult<CreateClusterResponse, CreateClusterError>> CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterRequest` | `src/AmazonEks/Requests/Clusters/CreateClusterRequest.cs` |
| `ClustersRequest` | `src/AmazonEks/Models/ClustersRequest.cs` |
| `CreateClusterResponse` | `src/AmazonEks/Models/CreateClusterResponse.cs` |
| `CreateClusterError` | `src/AmazonEks/Errors/CreateClusterError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DeleteCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteClusterResponse`
- **Result**: `Task<ApiResult<DeleteClusterResponse, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterRequest` | `src/AmazonEks/Requests/Clusters/DeleteClusterRequest.cs` |
| `DeleteClusterResponse` | `src/AmazonEks/Models/DeleteClusterResponse.cs` |
| `DeleteClusterError` | `src/AmazonEks/Errors/DeleteClusterError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DescribeCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeClusterResponse`
- **Result**: `Task<ApiResult<DescribeClusterResponse, DescribeClusterError>> DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterRequest` | `src/AmazonEks/Requests/Clusters/DescribeClusterRequest.cs` |
| `DescribeClusterResponse` | `src/AmazonEks/Models/DescribeClusterResponse.cs` |
| `DescribeClusterError` | `src/AmazonEks/Errors/DescribeClusterError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### ListClusters

- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `include` ← `Include`
- **Returns**: `ListClustersResponse`
- **Result**: `Task<ApiResult<ListClustersResponse, ListClustersError>> ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersRequest` | `src/AmazonEks/Requests/Clusters/ListClustersRequest.cs` |
| `ListClustersResponse` | `src/AmazonEks/Models/ListClustersResponse.cs` |
| `ListClustersError` | `src/AmazonEks/Errors/ListClustersError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

