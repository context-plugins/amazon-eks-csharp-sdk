<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPolicies — operations

Accessor: `client.AccessPolicies` · Source: `src/AmazonEks/Api/AccessPolicies.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAccessPolicy(AssociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`
- **Returns**: `AssociateAccessPolicyResponse`
- **Result**: `Task<ApiResult<AssociateAccessPolicyResponse, AssociateAccessPolicyError>> AssociateAccessPolicyAsResult(AssociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAccessPolicyRequest` | `src/AmazonEks/Requests/AccessPolicies/AssociateAccessPolicyRequest.cs` |
| `ClustersAccessEntriesAccessPoliciesRequest` | `src/AmazonEks/Models/ClustersAccessEntriesAccessPoliciesRequest.cs` |
| `AssociateAccessPolicyResponse` | `src/AmazonEks/Models/AssociateAccessPolicyResponse.cs` |
| `AssociateAccessPolicyError` | `src/AmazonEks/Errors/AssociateAccessPolicyError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DisassociateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAccessPolicy(DisassociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`, `PolicyArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAccessPolicyError>> DisassociateAccessPolicyAsResult(DisassociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAccessPolicyRequest` | `src/AmazonEks/Requests/AccessPolicies/DisassociateAccessPolicyRequest.cs` |
| `DisassociateAccessPolicyError` | `src/AmazonEks/Errors/DisassociateAccessPolicyError.cs` |
| `InvalidRequestException` | `src/AmazonEks/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessPolicies(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAccessPoliciesResponse`
- **Result**: `Task<ApiResult<ListAccessPoliciesResponse, ListAccessPoliciesError>> ListAccessPoliciesAsResult(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessPoliciesRequest` | `src/AmazonEks/Requests/AccessPolicies/ListAccessPoliciesRequest.cs` |
| `ListAccessPoliciesResponse` | `src/AmazonEks/Models/ListAccessPoliciesResponse.cs` |
| `ListAccessPoliciesError` | `src/AmazonEks/Errors/ListAccessPoliciesError.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListAssociatedAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedAccessPolicies(ListAssociatedAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `PrincipalArn`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAssociatedAccessPoliciesResponse`
- **Result**: `Task<ApiResult<ListAssociatedAccessPoliciesResponse, ListAssociatedAccessPoliciesError>> ListAssociatedAccessPoliciesAsResult(ListAssociatedAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedAccessPoliciesRequest` | `src/AmazonEks/Requests/AccessPolicies/ListAssociatedAccessPoliciesRequest.cs` |
| `ListAssociatedAccessPoliciesResponse` | `src/AmazonEks/Models/ListAssociatedAccessPoliciesResponse.cs` |
| `ListAssociatedAccessPoliciesError` | `src/AmazonEks/Errors/ListAssociatedAccessPoliciesError.cs` |
| `InvalidRequestException` | `src/AmazonEks/Models/InvalidRequestException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

