<!-- Generated file — do not edit; regenerated with the SDK. -->

# CertificateAuthorities — operations

Accessor: `client.CertificateAuthorities` · Source: `src/AmazonEks/Api/CertificateAuthorities.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCertificateAuthority(CreateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreateCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<CreateCertificateAuthorityResponse, CreateCertificateAuthorityError>> CreateCertificateAuthorityAsResult(CreateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCertificateAuthorityRequest` | `src/AmazonEks/Requests/CertificateAuthorities/CreateCertificateAuthorityRequest.cs` |
| `ClustersCertificateAuthoritiesRequest` | `src/AmazonEks/Models/ClustersCertificateAuthoritiesRequest.cs` |
| `CreateCertificateAuthorityResponse` | `src/AmazonEks/Models/CreateCertificateAuthorityResponse.cs` |
| `CreateCertificateAuthorityError` | `src/AmazonEks/Errors/CreateCertificateAuthorityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DeleteCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCertificateAuthority(DeleteCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CertificateAuthorityId`
- **Query params (wire ← C#)**: `clientRequestToken` ← `ClientRequestToken`
- **Returns**: `DeleteCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<DeleteCertificateAuthorityResponse, DeleteCertificateAuthorityError>> DeleteCertificateAuthorityAsResult(DeleteCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCertificateAuthorityRequest` | `src/AmazonEks/Requests/CertificateAuthorities/DeleteCertificateAuthorityRequest.cs` |
| `DeleteCertificateAuthorityResponse` | `src/AmazonEks/Models/DeleteCertificateAuthorityResponse.cs` |
| `DeleteCertificateAuthorityError` | `src/AmazonEks/Errors/DeleteCertificateAuthorityError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DescribeCertificateAuthority

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificateAuthority(DescribeCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `CertificateAuthorityId`
- **Returns**: `DescribeCertificateAuthorityResponse`
- **Result**: `Task<ApiResult<DescribeCertificateAuthorityResponse, DescribeCertificateAuthorityError>> DescribeCertificateAuthorityAsResult(DescribeCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificateAuthorityRequest` | `src/AmazonEks/Requests/CertificateAuthorities/DescribeCertificateAuthorityRequest.cs` |
| `DescribeCertificateAuthorityResponse` | `src/AmazonEks/Models/DescribeCertificateAuthorityResponse.cs` |
| `DescribeCertificateAuthorityError` | `src/AmazonEks/Errors/DescribeCertificateAuthorityError.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### ListCertificateAuthorities

- **Auth**: `options.Sigv4`
- **Signature**: `ListCertificateAuthorities(ListCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListCertificateAuthoritiesResponse`
- **Result**: `Task<ApiResult<ListCertificateAuthoritiesResponse, ListCertificateAuthoritiesError>> ListCertificateAuthoritiesAsResult(ListCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCertificateAuthoritiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCertificateAuthoritiesRequest` | `src/AmazonEks/Requests/CertificateAuthorities/ListCertificateAuthoritiesRequest.cs` |
| `ListCertificateAuthoritiesResponse` | `src/AmazonEks/Models/ListCertificateAuthoritiesResponse.cs` |
| `ListCertificateAuthoritiesError` | `src/AmazonEks/Errors/ListCertificateAuthoritiesError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

