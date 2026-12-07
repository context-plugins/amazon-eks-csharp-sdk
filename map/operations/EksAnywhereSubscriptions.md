<!-- Generated file — do not edit; regenerated with the SDK. -->

# EksAnywhereSubscriptions — operations

Accessor: `client.EksAnywhereSubscriptions` · Source: `src/AmazonEks/Api/EksAnywhereSubscriptions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEksAnywhereSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEksAnywhereSubscription(CreateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEksAnywhereSubscriptionResponse`
- **Error**: `ApiException<CreateEksAnywhereSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEksAnywhereSubscriptionRequest` | `src/AmazonEks/Requests/EksAnywhereSubscriptions/CreateEksAnywhereSubscriptionRequest.cs` |
| `EksAnywhereSubscriptionsRequest` | `src/AmazonEks/Models/EksAnywhereSubscriptionsRequest.cs` |
| `CreateEksAnywhereSubscriptionResponse` | `src/AmazonEks/Models/CreateEksAnywhereSubscriptionResponse.cs` |
| `CreateEksAnywhereSubscriptionError` | `src/AmazonEks/Errors/CreateEksAnywhereSubscriptionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### DeleteEksAnywhereSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEksAnywhereSubscription(DeleteEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DeleteEksAnywhereSubscriptionResponse`
- **Error**: `ApiException<DeleteEksAnywhereSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEksAnywhereSubscriptionRequest` | `src/AmazonEks/Requests/EksAnywhereSubscriptions/DeleteEksAnywhereSubscriptionRequest.cs` |
| `DeleteEksAnywhereSubscriptionResponse` | `src/AmazonEks/Models/DeleteEksAnywhereSubscriptionResponse.cs` |
| `DeleteEksAnywhereSubscriptionError` | `src/AmazonEks/Errors/DeleteEksAnywhereSubscriptionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

### DescribeEksAnywhereSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEksAnywhereSubscription(DescribeEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DescribeEksAnywhereSubscriptionResponse`
- **Error**: `ApiException<DescribeEksAnywhereSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEksAnywhereSubscriptionRequest` | `src/AmazonEks/Requests/EksAnywhereSubscriptions/DescribeEksAnywhereSubscriptionRequest.cs` |
| `DescribeEksAnywhereSubscriptionResponse` | `src/AmazonEks/Models/DescribeEksAnywhereSubscriptionResponse.cs` |
| `DescribeEksAnywhereSubscriptionError` | `src/AmazonEks/Errors/DescribeEksAnywhereSubscriptionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### ListEksAnywhereSubscriptions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEksAnywhereSubscriptions(ListEksAnywhereSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `includeStatus` ← `IncludeStatus`
- **Returns**: `ListEksAnywhereSubscriptionsResponse`
- **Error**: `ApiException<ListEksAnywhereSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEksAnywhereSubscriptionsRequest` | `src/AmazonEks/Requests/EksAnywhereSubscriptions/ListEksAnywhereSubscriptionsRequest.cs` |
| `IncludeStatus` | `src/AmazonEks/Models/Enums/IncludeStatus.cs` |
| `ListEksAnywhereSubscriptionsResponse` | `src/AmazonEks/Models/ListEksAnywhereSubscriptionsResponse.cs` |
| `ListEksAnywhereSubscriptionsError` | `src/AmazonEks/Errors/ListEksAnywhereSubscriptionsError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonEks/Models/ServiceUnavailableException.cs` |

### UpdateEksAnywhereSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEksAnywhereSubscription(UpdateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UpdateEksAnywhereSubscriptionResponse`
- **Error**: `ApiException<UpdateEksAnywhereSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetClientException([NotNullWhen(true)] out ClientException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetServerException([NotNullWhen(true)] out ServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEksAnywhereSubscriptionRequest` | `src/AmazonEks/Requests/EksAnywhereSubscriptions/UpdateEksAnywhereSubscriptionRequest.cs` |
| `EksAnywhereSubscriptionsRequestUpdateEksAnywhereSubscription` | `src/AmazonEks/Models/EksAnywhereSubscriptionsRequestUpdateEksAnywhereSubscription.cs` |
| `UpdateEksAnywhereSubscriptionResponse` | `src/AmazonEks/Models/UpdateEksAnywhereSubscriptionResponse.cs` |
| `UpdateEksAnywhereSubscriptionError` | `src/AmazonEks/Errors/UpdateEksAnywhereSubscriptionError.cs` |
| `ClientException` | `src/AmazonEks/Models/ClientException.cs` |
| `ResourceNotFoundException` | `src/AmazonEks/Models/ResourceNotFoundException.cs` |
| `ServerException` | `src/AmazonEks/Models/ServerException.cs` |

