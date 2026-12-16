<!-- Generated file — do not edit; regenerated with the SDK. -->

# NodeGroups — operations

Accessor: `client.NodeGroups` · Source: `src/AmazonEks/Api/NodeGroups.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNodegroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNodegroup(CreateNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateNodegroupResponse`
- **Result**: `Task<ApiResult<CreateNodegroupResponse, CreateNodegroupError>> CreateNodegroupAsResult(CreateNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateNodegroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNodegroupRequest` | `src/AmazonEks/Requests/NodeGroups/CreateNodegroupRequest.cs` |
| `ClustersNodeGroupsRequest` | `src/AmazonEks/Models/ClustersNodeGroupsRequest.cs` |
| `CreateNodegroupResponse` | `src/AmazonEks/Models/CreateNodegroupResponse.cs` |
| `CreateNodegroupError` | `src/AmazonEks/Errors/CreateNodegroupError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DeleteNodegroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNodegroup(DeleteNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `NodegroupName`
- **Returns**: `DeleteNodegroupResponse`
- **Result**: `Task<ApiResult<DeleteNodegroupResponse, DeleteNodegroupError>> DeleteNodegroupAsResult(DeleteNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNodegroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNodegroupRequest` | `src/AmazonEks/Requests/NodeGroups/DeleteNodegroupRequest.cs` |
| `DeleteNodegroupResponse` | `src/AmazonEks/Models/DeleteNodegroupResponse.cs` |
| `DeleteNodegroupError` | `src/AmazonEks/Errors/DeleteNodegroupError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DescribeNodegroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNodegroup(DescribeNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `NodegroupName`
- **Returns**: `DescribeNodegroupResponse`
- **Result**: `Task<ApiResult<DescribeNodegroupResponse, DescribeNodegroupError>> DescribeNodegroupAsResult(DescribeNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeNodegroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeNodegroupRequest` | `src/AmazonEks/Requests/NodeGroups/DescribeNodegroupRequest.cs` |
| `DescribeNodegroupResponse` | `src/AmazonEks/Models/DescribeNodegroupResponse.cs` |
| `DescribeNodegroupError` | `src/AmazonEks/Errors/DescribeNodegroupError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### ListNodegroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListNodegroups(ListNodegroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListNodegroupsResponse`
- **Result**: `Task<ApiResult<ListNodegroupsResponse, ListNodegroupsError>> ListNodegroupsAsResult(ListNodegroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNodegroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNodegroupsRequest` | `src/AmazonEks/Requests/NodeGroups/ListNodegroupsRequest.cs` |
| `ListNodegroupsResponse` | `src/AmazonEks/Models/ListNodegroupsResponse.cs` |
| `ListNodegroupsError` | `src/AmazonEks/Errors/ListNodegroupsError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

