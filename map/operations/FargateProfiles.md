<!-- Generated file — do not edit; regenerated with the SDK. -->

# FargateProfiles — operations

Accessor: `client.FargateProfiles` · Source: `src/AmazonEks/Api/FargateProfiles.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFargateProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFargateProfile(CreateFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateFargateProfileResponse`
- **Result**: `Task<ApiResult<CreateFargateProfileResponse, CreateFargateProfileError>> CreateFargateProfileAsResult(CreateFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFargateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFargateProfileRequest` | `src/AmazonEks/Requests/FargateProfiles/CreateFargateProfileRequest.cs` |
| `ClustersFargateProfilesRequest` | `src/AmazonEks/Models/ClustersFargateProfilesRequest.cs` |
| `CreateFargateProfileResponse` | `src/AmazonEks/Models/CreateFargateProfileResponse.cs` |
| `CreateFargateProfileError` | `src/AmazonEks/Errors/CreateFargateProfileError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeleteFargateProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFargateProfile(DeleteFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `FargateProfileName`
- **Returns**: `DeleteFargateProfileResponse`
- **Result**: `Task<ApiResult<DeleteFargateProfileResponse, DeleteFargateProfileError>> DeleteFargateProfileAsResult(DeleteFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFargateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFargateProfileRequest` | `src/AmazonEks/Requests/FargateProfiles/DeleteFargateProfileRequest.cs` |
| `DeleteFargateProfileResponse` | `src/AmazonEks/Models/DeleteFargateProfileResponse.cs` |
| `DeleteFargateProfileError` | `src/AmazonEks/Errors/DeleteFargateProfileError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeFargateProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFargateProfile(DescribeFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `FargateProfileName`
- **Returns**: `DescribeFargateProfileResponse`
- **Result**: `Task<ApiResult<DescribeFargateProfileResponse, DescribeFargateProfileError>> DescribeFargateProfileAsResult(DescribeFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFargateProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFargateProfileRequest` | `src/AmazonEks/Requests/FargateProfiles/DescribeFargateProfileRequest.cs` |
| `DescribeFargateProfileResponse` | `src/AmazonEks/Models/DescribeFargateProfileResponse.cs` |
| `DescribeFargateProfileError` | `src/AmazonEks/Errors/DescribeFargateProfileError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListFargateProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListFargateProfiles(ListFargateProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFargateProfilesResponse`
- **Result**: `Task<ApiResult<ListFargateProfilesResponse, ListFargateProfilesError>> ListFargateProfilesAsResult(ListFargateProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFargateProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFargateProfilesRequest` | `src/AmazonEks/Requests/FargateProfiles/ListFargateProfilesRequest.cs` |
| `ListFargateProfilesResponse` | `src/AmazonEks/Models/ListFargateProfilesResponse.cs` |
| `ListFargateProfilesError` | `src/AmazonEks/Errors/ListFargateProfilesError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

