<!-- Generated file — do not edit; regenerated with the SDK. -->

# PodIdentityAssociations — operations

Accessor: `client.PodIdentityAssociations` · Source: `src/AmazonEks/Api/PodIdentityAssociations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePodIdentityAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePodIdentityAssociation(CreatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Returns**: `CreatePodIdentityAssociationResponse`
- **Error**: `ApiException<CreatePodIdentityAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [409] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePodIdentityAssociationRequest` | `src/AmazonEks/Requests/PodIdentityAssociations/CreatePodIdentityAssociationRequest.cs` |
| `ClustersPodIdentityAssociationsRequest` | `src/AmazonEks/Models/ClustersPodIdentityAssociationsRequest.cs` |
| `CreatePodIdentityAssociationResponse` | `src/AmazonEks/Models/CreatePodIdentityAssociationResponse.cs` |
| `CreatePodIdentityAssociationError` | `src/AmazonEks/Errors/CreatePodIdentityAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ResourceInUseException` | `src/AmazonEks/Models/ResourceInUseException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DeletePodIdentityAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePodIdentityAssociation(DeletePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AssociationId`
- **Returns**: `DeletePodIdentityAssociationResponse`
- **Error**: `ApiException<DeletePodIdentityAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePodIdentityAssociationRequest` | `src/AmazonEks/Requests/PodIdentityAssociations/DeletePodIdentityAssociationRequest.cs` |
| `DeletePodIdentityAssociationResponse` | `src/AmazonEks/Models/DeletePodIdentityAssociationResponse.cs` |
| `DeletePodIdentityAssociationError` | `src/AmazonEks/Errors/DeletePodIdentityAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribePodIdentityAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePodIdentityAssociation(DescribePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AssociationId`
- **Returns**: `DescribePodIdentityAssociationResponse`
- **Error**: `ApiException<DescribePodIdentityAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePodIdentityAssociationRequest` | `src/AmazonEks/Requests/PodIdentityAssociations/DescribePodIdentityAssociationRequest.cs` |
| `DescribePodIdentityAssociationResponse` | `src/AmazonEks/Models/DescribePodIdentityAssociationResponse.cs` |
| `DescribePodIdentityAssociationError` | `src/AmazonEks/Errors/DescribePodIdentityAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### ListPodIdentityAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListPodIdentityAssociations(ListPodIdentityAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`
- **Query params (wire ← C#)**: `namespace` ← `Namespace`, `serviceAccount` ← `ServiceAccount`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPodIdentityAssociationsResponse`
- **Error**: `ApiException<ListPodIdentityAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPodIdentityAssociationsRequest` | `src/AmazonEks/Requests/PodIdentityAssociations/ListPodIdentityAssociationsRequest.cs` |
| `ListPodIdentityAssociationsResponse` | `src/AmazonEks/Models/ListPodIdentityAssociationsResponse.cs` |
| `ListPodIdentityAssociationsError` | `src/AmazonEks/Errors/ListPodIdentityAssociationsError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### UpdatePodIdentityAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePodIdentityAssociation(UpdatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterName`, `AssociationId`
- **Returns**: `UpdatePodIdentityAssociationResponse`
- **Error**: `ApiException<UpdatePodIdentityAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePodIdentityAssociationRequest` | `src/AmazonEks/Requests/PodIdentityAssociations/UpdatePodIdentityAssociationRequest.cs` |
| `ClustersPodIdentityAssociationsRequestUpdatePodIdentityAssociation` | `src/AmazonEks/Models/ClustersPodIdentityAssociationsRequestUpdatePodIdentityAssociation.cs` |
| `UpdatePodIdentityAssociationResponse` | `src/AmazonEks/Models/UpdatePodIdentityAssociationResponse.cs` |
| `UpdatePodIdentityAssociationError` | `src/AmazonEks/Errors/UpdatePodIdentityAssociationError.cs` |
| `InvalidParameterException` | `src/AmazonEks/Models/InvalidParameterException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

