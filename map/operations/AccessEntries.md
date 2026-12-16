<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessEntries — operations

Accessor: `client.AccessEntries` · Source: `src/AmazonEks/Api/AccessEntries.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessEntry

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessEntry(CreateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateAccessEntryResponse`
- **Result**: `Task<ApiResult<CreateAccessEntryResponse, CreateAccessEntryError>> CreateAccessEntryAsResult(CreateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessEntryRequest` | `src/AmazonEks/Requests/AccessEntries/CreateAccessEntryRequest.cs` |
| `ClustersAccessEntriesRequest` | `src/AmazonEks/Models/ClustersAccessEntriesRequest.cs` |
| `CreateAccessEntryResponse` | `src/AmazonEks/Models/CreateAccessEntryResponse.cs` |
| `CreateAccessEntryError` | `src/AmazonEks/Errors/CreateAccessEntryError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeleteAccessEntry

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessEntry(DeleteAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAccessEntryError>> DeleteAccessEntryAsResult(DeleteAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessEntryRequest` | `src/AmazonEks/Requests/AccessEntries/DeleteAccessEntryRequest.cs` |
| `DeleteAccessEntryError` | `src/AmazonEks/Errors/DeleteAccessEntryError.cs` |
| `InvalidRequestException` | `src/AmazonEks/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeAccessEntry

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccessEntry(DescribeAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`
- **Returns**: `DescribeAccessEntryResponse`
- **Result**: `Task<ApiResult<DescribeAccessEntryResponse, DescribeAccessEntryError>> DescribeAccessEntryAsResult(DescribeAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccessEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccessEntryRequest` | `src/AmazonEks/Requests/AccessEntries/DescribeAccessEntryRequest.cs` |
| `DescribeAccessEntryResponse` | `src/AmazonEks/Models/DescribeAccessEntryResponse.cs` |
| `DescribeAccessEntryError` | `src/AmazonEks/Errors/DescribeAccessEntryError.cs` |
| `InvalidRequestException` | `src/AmazonEks/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListAccessEntries

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessEntries(ListAccessEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `associatedPolicyArn` ← `AssociatedPolicyArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAccessEntriesResponse`
- **Result**: `Task<ApiResult<ListAccessEntriesResponse, ListAccessEntriesError>> ListAccessEntriesAsResult(ListAccessEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessEntriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessEntriesRequest` | `src/AmazonEks/Requests/AccessEntries/ListAccessEntriesRequest.cs` |
| `ListAccessEntriesResponse` | `src/AmazonEks/Models/ListAccessEntriesResponse.cs` |
| `ListAccessEntriesError` | `src/AmazonEks/Errors/ListAccessEntriesError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdateAccessEntry

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccessEntry(UpdateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`
- **Returns**: `UpdateAccessEntryResponse`
- **Result**: `Task<ApiResult<UpdateAccessEntryResponse, UpdateAccessEntryError>> UpdateAccessEntryAsResult(UpdateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccessEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccessEntryRequest` | `src/AmazonEks/Requests/AccessEntries/UpdateAccessEntryRequest.cs` |
| `ClustersAccessEntriesRequestUpdateAccessEntry` | `src/AmazonEks/Models/ClustersAccessEntriesRequestUpdateAccessEntry.cs` |
| `UpdateAccessEntryResponse` | `src/AmazonEks/Models/UpdateAccessEntryResponse.cs` |
| `UpdateAccessEntryError` | `src/AmazonEks/Errors/UpdateAccessEntryError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

