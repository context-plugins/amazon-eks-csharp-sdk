# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEksClient](src/AmazonEks/AmazonEksClient.cs)

## AccessEntries

> Source: [AccessEntries](src/AmazonEks/Api/AccessEntries.cs)

<details>
<summary><code>Task&lt;CreateAccessEntryResponse&gt; CreateAccessEntry(CreateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an access entry. An access entry allows an IAM principal to access your cluster. Access entries can replace the need to maintain entries in the aws-auth ConfigMap for authentication. You have the following options for authorizing an IAM principal to access Kubernetes objects on your cluster: Kubernetes role-based access control (RBAC), Amazon EKS, or both. Kubernetes RBAC authorization requires you to create and manage Kubernetes Role, ClusterRole, RoleBinding, and ClusterRoleBinding objects, in addition to managing access entries. If you use Amazon EKS authorization exclusively, you don't need to create and manage Kubernetes Role, ClusterRole, RoleBinding, and ClusterRoleBinding objects. For more information about access entries, see Access entries in the Amazon EKS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessEntries.CreateAccessEntry(new CreateAccessEntryRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type CreateAccessEntryResponse
}
catch (ApiException<CreateAccessEntryError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessEntries.CreateAccessEntryAsResult(new CreateAccessEntryRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAccessEntryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessEntryRequest](src/AmazonEks/Requests/AccessEntries/CreateAccessEntryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccessEntryResponse](src/AmazonEks/Models/CreateAccessEntryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateAccessEntryError](src/AmazonEks/Errors/CreateAccessEntryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAccessEntryResponse, CreateAccessEntryError&gt;&gt; CreateAccessEntryAsResult(CreateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccessEntry(DeleteAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an access entry. Deleting an access entry of a type other than Standard can cause your cluster to function improperly. If you delete an access entry in error, you can recreate it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessEntries.DeleteAccessEntry(new DeleteAccessEntryRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccessEntryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessEntries.DeleteAccessEntryAsResult(new DeleteAccessEntryRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessEntryRequest](src/AmazonEks/Requests/AccessEntries/DeleteAccessEntryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessEntryError](src/AmazonEks/Errors/DeleteAccessEntryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAccessEntryError&gt;&gt; DeleteAccessEntryAsResult(DeleteAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccessEntryResponse&gt; DescribeAccessEntry(DescribeAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an access entry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessEntries.DescribeAccessEntry(new DescribeAccessEntryRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAccessEntryResponse
}
catch (ApiException<DescribeAccessEntryError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessEntries.DescribeAccessEntryAsResult(new DescribeAccessEntryRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAccessEntryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccessEntryRequest](src/AmazonEks/Requests/AccessEntries/DescribeAccessEntryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccessEntryResponse](src/AmazonEks/Models/DescribeAccessEntryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeAccessEntryError](src/AmazonEks/Errors/DescribeAccessEntryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAccessEntryResponse, DescribeAccessEntryError&gt;&gt; DescribeAccessEntryAsResult(DescribeAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessEntriesResponse&gt; ListAccessEntries(ListAccessEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the access entries for your cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessEntries.ListAccessEntries(new ListAccessEntriesRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListAccessEntriesResponse
}
catch (ApiException<ListAccessEntriesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessEntries.ListAccessEntriesAsResult(new ListAccessEntriesRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAccessEntriesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessEntriesRequest](src/AmazonEks/Requests/AccessEntries/ListAccessEntriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessEntriesResponse](src/AmazonEks/Models/ListAccessEntriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListAccessEntriesError](src/AmazonEks/Errors/ListAccessEntriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAccessEntriesResponse, ListAccessEntriesError&gt;&gt; ListAccessEntriesAsResult(ListAccessEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAccessEntryResponse&gt; UpdateAccessEntry(UpdateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an access entry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessEntries.UpdateAccessEntry(new UpdateAccessEntryRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAccessEntryResponse
}
catch (ApiException<UpdateAccessEntryError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessEntries.UpdateAccessEntryAsResult(new UpdateAccessEntryRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAccessEntryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccessEntryRequest](src/AmazonEks/Requests/AccessEntries/UpdateAccessEntryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAccessEntryResponse](src/AmazonEks/Models/UpdateAccessEntryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateAccessEntryError](src/AmazonEks/Errors/UpdateAccessEntryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAccessEntryResponse, UpdateAccessEntryError&gt;&gt; UpdateAccessEntryAsResult(UpdateAccessEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AccessPolicies

> Source: [AccessPolicies](src/AmazonEks/Api/AccessPolicies.cs)

<details>
<summary><code>Task&lt;AssociateAccessPolicyResponse&gt; AssociateAccessPolicy(AssociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an access policy and its scope to an access entry. For more information about associating access policies, see Associating and disassociating access policies to and from access entries in the Amazon EKS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.AssociateAccessPolicy(new AssociateAccessPolicyRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
    });
    // TODO: Handle 'response' of type AssociateAccessPolicyResponse
}
catch (ApiException<AssociateAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPolicies.AssociateAccessPolicyAsResult(new AssociateAccessPolicyRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateAccessPolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAccessPolicyRequest](src/AmazonEks/Requests/AccessPolicies/AssociateAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateAccessPolicyResponse](src/AmazonEks/Models/AssociateAccessPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[AssociateAccessPolicyError](src/AmazonEks/Errors/AssociateAccessPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateAccessPolicyResponse, AssociateAccessPolicyError&gt;&gt; AssociateAccessPolicyAsResult(AssociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateAccessPolicy(DisassociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an access policy from an access entry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.DisassociateAccessPolicy(new DisassociateAccessPolicyRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
        PolicyArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateAccessPolicyError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPolicies.DisassociateAccessPolicyAsResult(new DisassociateAccessPolicyRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
    PolicyArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAccessPolicyRequest](src/AmazonEks/Requests/AccessPolicies/DisassociateAccessPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DisassociateAccessPolicyError](src/AmazonEks/Errors/DisassociateAccessPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateAccessPolicyError&gt;&gt; DisassociateAccessPolicyAsResult(DisassociateAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessPoliciesResponse&gt; ListAccessPolicies(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the available access policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.ListAccessPolicies(new ListAccessPoliciesRequest());
    // TODO: Handle 'response' of type ListAccessPoliciesResponse
}
catch (ApiException<ListAccessPoliciesError> ex)
{
    if (ex.Error.TryGetServerException(out var error))
    {
        // TODO: Handle 'error' of type ServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPolicies.ListAccessPoliciesAsResult(new ListAccessPoliciesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAccessPoliciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessPoliciesRequest](src/AmazonEks/Requests/AccessPolicies/ListAccessPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessPoliciesResponse](src/AmazonEks/Models/ListAccessPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListAccessPoliciesError](src/AmazonEks/Errors/ListAccessPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAccessPoliciesResponse, ListAccessPoliciesError&gt;&gt; ListAccessPoliciesAsResult(ListAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssociatedAccessPoliciesResponse&gt; ListAssociatedAccessPolicies(ListAssociatedAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the access policies associated with an access entry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPolicies.ListAssociatedAccessPolicies(new ListAssociatedAccessPoliciesRequest
    {
        ClusterName = "some example string",
        PrincipalArn = "some example string",
    });
    // TODO: Handle 'response' of type ListAssociatedAccessPoliciesResponse
}
catch (ApiException<ListAssociatedAccessPoliciesError> ex)
{
    if (ex.Error.TryGetInvalidRequestException(out var error))
    {
        // TODO: Handle 'error' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPolicies.ListAssociatedAccessPoliciesAsResult(new ListAssociatedAccessPoliciesRequest
{
    ClusterName = "some example string",
    PrincipalArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssociatedAccessPoliciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssociatedAccessPoliciesRequest](src/AmazonEks/Requests/AccessPolicies/ListAssociatedAccessPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssociatedAccessPoliciesResponse](src/AmazonEks/Models/ListAssociatedAccessPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListAssociatedAccessPoliciesError](src/AmazonEks/Errors/ListAssociatedAccessPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssociatedAccessPoliciesResponse, ListAssociatedAccessPoliciesError&gt;&gt; ListAssociatedAccessPoliciesAsResult(ListAssociatedAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AddOns

> Source: [AddOns](src/AmazonEks/Api/AddOns.cs)

<details>
<summary><code>Task&lt;CreateAddonResponse&gt; CreateAddon(CreateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon EKS add-on. Amazon EKS add-ons help to automate the provisioning and lifecycle management of common operational software for Amazon EKS clusters. For more information, see Amazon EKS add-ons in the Amazon EKS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.CreateAddon(new CreateAddonRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type CreateAddonResponse
}
catch (ApiException<CreateAddonError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.CreateAddonAsResult(new CreateAddonRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAddonResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAddonRequest](src/AmazonEks/Requests/AddOns/CreateAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAddonResponse](src/AmazonEks/Models/CreateAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateAddonError](src/AmazonEks/Errors/CreateAddonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAddonResponse, CreateAddonError&gt;&gt; CreateAddonAsResult(CreateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAddonResponse&gt; DeleteAddon(DeleteAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon EKS add-on. When you remove an add-on, it's deleted from the cluster. You can always manually start an add-on on the cluster using the Kubernetes API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.DeleteAddon(new DeleteAddonRequest
    {
        ClusterName = "some example string",
        AddonName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAddonResponse
}
catch (ApiException<DeleteAddonError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.DeleteAddonAsResult(new DeleteAddonRequest
{
    ClusterName = "some example string",
    AddonName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteAddonResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAddonRequest](src/AmazonEks/Requests/AddOns/DeleteAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAddonResponse](src/AmazonEks/Models/DeleteAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteAddonError](src/AmazonEks/Errors/DeleteAddonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteAddonResponse, DeleteAddonError&gt;&gt; DeleteAddonAsResult(DeleteAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAddonResponse&gt; DescribeAddon(DescribeAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an Amazon EKS add-on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.DescribeAddon(new DescribeAddonRequest
    {
        ClusterName = "some example string",
        AddonName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAddonResponse
}
catch (ApiException<DescribeAddonError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.DescribeAddonAsResult(new DescribeAddonRequest
{
    ClusterName = "some example string",
    AddonName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAddonResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAddonRequest](src/AmazonEks/Requests/AddOns/DescribeAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAddonResponse](src/AmazonEks/Models/DescribeAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeAddonError](src/AmazonEks/Errors/DescribeAddonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAddonResponse, DescribeAddonError&gt;&gt; DescribeAddonAsResult(DescribeAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAddonConfigurationResponse&gt; DescribeAddonConfiguration(DescribeAddonConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns configuration options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.DescribeAddonConfiguration(new DescribeAddonConfigurationRequest
    {
        AddonName = "some example string",
        AddonVersion = "some example string",
    });
    // TODO: Handle 'response' of type DescribeAddonConfigurationResponse
}
catch (ApiException<DescribeAddonConfigurationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.DescribeAddonConfigurationAsResult(new DescribeAddonConfigurationRequest
{
    AddonName = "some example string",
    AddonVersion = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAddonConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAddonConfigurationRequest](src/AmazonEks/Requests/AddOns/DescribeAddonConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAddonConfigurationResponse](src/AmazonEks/Models/DescribeAddonConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeAddonConfigurationError](src/AmazonEks/Errors/DescribeAddonConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAddonConfigurationResponse, DescribeAddonConfigurationError&gt;&gt; DescribeAddonConfigurationAsResult(DescribeAddonConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAddonVersionsResponse&gt; DescribeAddonVersions(DescribeAddonVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the versions for an add-on. Information such as the Kubernetes versions that you can use the add-on with, the owner, publisher, and the type of the add-on are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.DescribeAddonVersions(new DescribeAddonVersionsRequest());
    // TODO: Handle 'response' of type DescribeAddonVersionsResponse
}
catch (ApiException<DescribeAddonVersionsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.DescribeAddonVersionsAsResult(new DescribeAddonVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAddonVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAddonVersionsRequest](src/AmazonEks/Requests/AddOns/DescribeAddonVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAddonVersionsResponse](src/AmazonEks/Models/DescribeAddonVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeAddonVersionsError](src/AmazonEks/Errors/DescribeAddonVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAddonVersionsResponse, DescribeAddonVersionsError&gt;&gt; DescribeAddonVersionsAsResult(DescribeAddonVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAddonsResponse&gt; ListAddons(ListAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the installed add-ons.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AddOns.ListAddons(new ListAddonsRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type ListAddonsResponse
}
catch (ApiException<ListAddonsError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AddOns.ListAddonsAsResult(new ListAddonsRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAddonsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAddonsRequest](src/AmazonEks/Requests/AddOns/ListAddonsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAddonsResponse](src/AmazonEks/Models/ListAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListAddonsError](src/AmazonEks/Errors/ListAddonsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAddonsResponse, ListAddonsError&gt;&gt; ListAddonsAsResult(ListAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Capabilities

> Source: [Capabilities](src/AmazonEks/Api/Capabilities.cs)

<details>
<summary><code>Task&lt;CreateCapabilityResponse&gt; CreateCapability(CreateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a managed capability resource for an Amazon EKS cluster. Capabilities provide fully managed capabilities to build and scale with Kubernetes. When you create a capability, Amazon EKSprovisions and manages the infrastructure required to run the capability outside of your cluster. This approach reduces operational overhead and preserves cluster resources. You can only create one Capability of each type on a given Amazon EKS cluster. Valid types are Argo CD for declarative GitOps deployment, Amazon Web Services Controllers for Kubernetes (ACK) for resource management, and Kube Resource Orchestrator (KRO) for Kubernetes custom resource orchestration. For more information, see EKS Capabilities in the Amazon EKS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capabilities.CreateCapability(new CreateCapabilityRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type CreateCapabilityResponse
}
catch (ApiException<CreateCapabilityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Capabilities.CreateCapabilityAsResult(new CreateCapabilityRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCapabilityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCapabilityRequest](src/AmazonEks/Requests/Capabilities/CreateCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCapabilityResponse](src/AmazonEks/Models/CreateCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateCapabilityError](src/AmazonEks/Errors/CreateCapabilityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCapabilityResponse, CreateCapabilityError&gt;&gt; CreateCapabilityAsResult(CreateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCapabilityResponse&gt; DeleteCapability(DeleteCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a managed capability from your Amazon EKS cluster. When you delete a capability, Amazon EKS removes the capability infrastructure but retains all resources that were managed by the capability. Before deleting a capability, you should delete all Kubernetes resources that were created by the capability. After the capability is deleted, these resources become difficult to manage because the controller that managed them is no longer available. To delete resources before removing the capability, use kubectl delete or remove them through your GitOps workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capabilities.DeleteCapability(new DeleteCapabilityRequest
    {
        ClusterName = "some example string",
        CapabilityName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCapabilityResponse
}
catch (ApiException<DeleteCapabilityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Capabilities.DeleteCapabilityAsResult(new DeleteCapabilityRequest
{
    ClusterName = "some example string",
    CapabilityName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCapabilityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCapabilityRequest](src/AmazonEks/Requests/Capabilities/DeleteCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCapabilityResponse](src/AmazonEks/Models/DeleteCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteCapabilityError](src/AmazonEks/Errors/DeleteCapabilityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCapabilityResponse, DeleteCapabilityError&gt;&gt; DeleteCapabilityAsResult(DeleteCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCapabilityResponse&gt; DescribeCapability(DescribeCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a specific managed capability in your Amazon EKS cluster, including its current status, configuration, health information, and any issues that may be affecting its operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capabilities.DescribeCapability(new DescribeCapabilityRequest
    {
        ClusterName = "some example string",
        CapabilityName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeCapabilityResponse
}
catch (ApiException<DescribeCapabilityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Capabilities.DescribeCapabilityAsResult(new DescribeCapabilityRequest
{
    ClusterName = "some example string",
    CapabilityName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCapabilityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCapabilityRequest](src/AmazonEks/Requests/Capabilities/DescribeCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCapabilityResponse](src/AmazonEks/Models/DescribeCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeCapabilityError](src/AmazonEks/Errors/DescribeCapabilityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCapabilityResponse, DescribeCapabilityError&gt;&gt; DescribeCapabilityAsResult(DescribeCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCapabilitiesResponse&gt; ListCapabilities(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all managed capabilities in your Amazon EKS cluster. You can use this operation to get an overview of all capabilities and their current status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capabilities.ListCapabilities(new ListCapabilitiesRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListCapabilitiesResponse
}
catch (ApiException<ListCapabilitiesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Capabilities.ListCapabilitiesAsResult(new ListCapabilitiesRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCapabilitiesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapabilitiesRequest](src/AmazonEks/Requests/Capabilities/ListCapabilitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCapabilitiesResponse](src/AmazonEks/Models/ListCapabilitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListCapabilitiesError](src/AmazonEks/Errors/ListCapabilitiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCapabilitiesResponse, ListCapabilitiesError&gt;&gt; ListCapabilitiesAsResult(ListCapabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCapabilityResponse&gt; UpdateCapability(UpdateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a managed capability in your Amazon EKS cluster. You can update the IAM role, configuration settings, and delete propagation policy for a capability. When you update a capability, Amazon EKS applies the changes and may restart capability components as needed. The capability remains available during the update process, but some operations may be temporarily unavailable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capabilities.UpdateCapability(new UpdateCapabilityRequest
    {
        ClusterName = "some example string",
        CapabilityName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCapabilityResponse
}
catch (ApiException<UpdateCapabilityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Capabilities.UpdateCapabilityAsResult(new UpdateCapabilityRequest
{
    ClusterName = "some example string",
    CapabilityName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateCapabilityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCapabilityRequest](src/AmazonEks/Requests/Capabilities/UpdateCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCapabilityResponse](src/AmazonEks/Models/UpdateCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateCapabilityError](src/AmazonEks/Errors/UpdateCapabilityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateCapabilityResponse, UpdateCapabilityError&gt;&gt; UpdateCapabilityAsResult(UpdateCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CertificateAuthorities

> Source: [CertificateAuthorities](src/AmazonEks/Api/CertificateAuthorities.cs)

<details>
<summary><code>Task&lt;CreateCertificateAuthorityResponse&gt; CreateCertificateAuthority(CreateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Appends a successor certificate authority (CA) to your cluster, beginning the CA rotation process. A cluster certificate authority is the root of trust for your cluster's control plane. It signs the certificates that secure communication between the Kubernetes API server and its clients, and its public certificate is distributed to your cluster's trust bundle so that worker nodes and clients can verify the API server's identity. Each cluster can have at most two certificate authorities at a time: the outgoing CA that's currently signing (its signingStatus is IN_USE) and one successor CA (signingStatus of NOT_USED) that you can later activate to complete the rotation. Appending a successor CA adds its public certificate to the cluster's trust bundle so that the cluster trusts both CAs simultaneously (the dual trust period), but it doesn't begin signing certificates. Amazon EKS then distributes the successor CA to the Amazon Web Services managed components in your cluster; you can track this through the CA's distributionStatus. The successor CA can't be activated until its distributionStatus is COMPLETE. To activate it as the cluster's signer, use ActivateCertificateAuthority . This

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateAuthorities.CreateCertificateAuthority(new CreateCertificateAuthorityRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type CreateCertificateAuthorityResponse
}
catch (ApiException<CreateCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CertificateAuthorities.CreateCertificateAuthorityAsResult(
    new CreateCertificateAuthorityRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCertificateAuthorityRequest](src/AmazonEks/Requests/CertificateAuthorities/CreateCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCertificateAuthorityResponse](src/AmazonEks/Models/CreateCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateCertificateAuthorityError](src/AmazonEks/Errors/CreateCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCertificateAuthorityResponse, CreateCertificateAuthorityError&gt;&gt; CreateCertificateAuthorityAsResult(CreateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCertificateAuthorityResponse&gt; DeleteCertificateAuthority(DeleteCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a certificate authority (CA) from your cluster. Deleting a certificate authority removes its public certificate from the cluster's trust bundle. You can't delete the certificate authority that's currently signing certificates for the cluster (its signingStatus is IN_USE) — to remove the outgoing CA, first activate the successor CA with ActivateCertificateAuthority . Amazon EKS also protects a successor CA from deletion in certain cases to keep a valid rotation path — for example, a successor that Amazon EKS appended can't be deleted while it's the only successor on the cluster. This is an asynchronous operation that returns an update object.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateAuthorities.DeleteCertificateAuthority(new DeleteCertificateAuthorityRequest
    {
        ClusterName = "some example string",
        CertificateAuthorityId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCertificateAuthorityResponse
}
catch (ApiException<DeleteCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CertificateAuthorities.DeleteCertificateAuthorityAsResult(
    new DeleteCertificateAuthorityRequest
    {
        ClusterName = "some example string",
        CertificateAuthorityId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCertificateAuthorityRequest](src/AmazonEks/Requests/CertificateAuthorities/DeleteCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCertificateAuthorityResponse](src/AmazonEks/Models/DeleteCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteCertificateAuthorityError](src/AmazonEks/Errors/DeleteCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteCertificateAuthorityResponse, DeleteCertificateAuthorityError&gt;&gt; DeleteCertificateAuthorityAsResult(DeleteCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCertificateAuthorityResponse&gt; DescribeCertificateAuthority(DescribeCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a certificate authority (CA) in your cluster, including its validity period, signing and distribution status, provenance, scheduled auto-activation events, and public certificate data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateAuthorities.DescribeCertificateAuthority(
        new DescribeCertificateAuthorityRequest
        {
            ClusterName = "some example string",
            CertificateAuthorityId = "some example string",
        });
    // TODO: Handle 'response' of type DescribeCertificateAuthorityResponse
}
catch (ApiException<DescribeCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CertificateAuthorities.DescribeCertificateAuthorityAsResult(
    new DescribeCertificateAuthorityRequest
    {
        ClusterName = "some example string",
        CertificateAuthorityId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificateAuthorityRequest](src/AmazonEks/Requests/CertificateAuthorities/DescribeCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCertificateAuthorityResponse](src/AmazonEks/Models/DescribeCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificateAuthorityError](src/AmazonEks/Errors/DescribeCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCertificateAuthorityResponse, DescribeCertificateAuthorityError&gt;&gt; DescribeCertificateAuthorityAsResult(DescribeCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCertificateAuthoritiesResponse&gt; ListCertificateAuthorities(ListCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the certificate authorities (CAs) for your cluster. A cluster has at most two certificate authorities: the outgoing CA that's currently signing and, during a rotation, one successor CA.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CertificateAuthorities.ListCertificateAuthorities(new ListCertificateAuthoritiesRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListCertificateAuthoritiesResponse
}
catch (ApiException<ListCertificateAuthoritiesError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CertificateAuthorities.ListCertificateAuthoritiesAsResult(
    new ListCertificateAuthoritiesRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListCertificateAuthoritiesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCertificateAuthoritiesRequest](src/AmazonEks/Requests/CertificateAuthorities/ListCertificateAuthoritiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCertificateAuthoritiesResponse](src/AmazonEks/Models/ListCertificateAuthoritiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListCertificateAuthoritiesError](src/AmazonEks/Errors/ListCertificateAuthoritiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListCertificateAuthoritiesResponse, ListCertificateAuthoritiesError&gt;&gt; ListCertificateAuthoritiesAsResult(ListCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Clusters

> Source: [Clusters](src/AmazonEks/Api/Clusters.cs)

<details>
<summary><code>Task&lt;CreateClusterResponse&gt; CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon EKS control plane. The Amazon EKS control plane consists of control plane instances that run the Kubernetes software, such as etcd and the API server. The control plane runs in an account managed by Amazon Web Services, and the Kubernetes API is exposed by the Amazon EKS API server endpoint. Each Amazon EKS cluster control plane is single tenant and unique. It runs on its own set of Amazon EC2 instances. The cluster control plane is provisioned across multiple Availability Zones and fronted by an Elastic Load Balancing Network Load Balancer. Amazon EKS also provisions elastic network interfaces in your VPC subnets to provide connectivity from the control plane instances to the nodes (for example, to support kubectl exec, logs, and proxy data flows). Amazon EKS nodes run in your Amazon Web Services account and connect to your cluster's control plane over the Kubernetes API server endpoint and a certificate file that is created for your cluster. You can use the endpointPublicAccess and endpointPrivateAccess parameters to enable or disable public and private access to your cluster's Kubernetes API server endpoint. By default, public access is enabled, and private acc

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.CreateCluster(new CreateClusterRequest
    {
        Body = new ClustersRequest
        {
            Name = "prod",
            Version = "1.10",
            RoleArn = "arn:aws:iam::012345678910:role/eks-service-role-AWSServiceRoleForAmazonEKS-J7ONKE3BQ4PI",
            ResourcesVpcConfig = new VpcConfigRequest
            {
                SubnetIds = ["subnet-6782e71e", "subnet-e7e761ac"],
                SecurityGroupIds = ["sg-6979fe18"],
            },
            ClientRequestToken = "1d2129a1-3d38-460a-9756-e5b91fddb951",
        },
    });
    // TODO: Handle 'response' of type CreateClusterResponse
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.CreateClusterAsResult(new CreateClusterRequest
{
    Body = new ClustersRequest
    {
        Name = "prod",
        Version = "1.10",
        RoleArn = "arn:aws:iam::012345678910:role/eks-service-role-AWSServiceRoleForAmazonEKS-J7ONKE3BQ4PI",
        ResourcesVpcConfig = new VpcConfigRequest
        {
            SubnetIds = ["subnet-6782e71e", "subnet-e7e761ac"],
            SecurityGroupIds = ["sg-6979fe18"],
        },
        ClientRequestToken = "1d2129a1-3d38-460a-9756-e5b91fddb951",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterRequest](src/AmazonEks/Requests/Clusters/CreateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterResponse](src/AmazonEks/Models/CreateClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonEks/Errors/CreateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateClusterResponse, CreateClusterError&gt;&gt; CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteClusterResponse&gt; DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon EKS cluster control plane. If you have active services and ingress resources in your cluster that are associated with a load balancer, you must delete those services before deleting the cluster so that the load balancers are deleted properly. Otherwise, you can have orphaned resources in your VPC that prevent you from being able to delete the VPC. For more information, see Deleting a cluster in the Amazon EKS User Guide. If you have managed node groups or Fargate profiles attached to the cluster, you must delete them first. For more information, see DeleteNodgroup and DeleteFargateProfile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DeleteCluster(new DeleteClusterRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteClusterResponse
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DeleteClusterAsResult(new DeleteClusterRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterRequest](src/AmazonEks/Requests/Clusters/DeleteClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterResponse](src/AmazonEks/Models/DeleteClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonEks/Errors/DeleteClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteClusterResponse, DeleteClusterError&gt;&gt; DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeClusterResponse&gt; DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an Amazon EKS cluster. The API server endpoint and certificate authority data returned by this operation are required for kubelet and kubectl to communicate with your Kubernetes API server. For more information, see Creating or updating a kubeconfig file for an Amazon EKS cluster. The API server endpoint and certificate authority data aren't available until the cluster reaches the ACTIVE state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DescribeCluster(new DescribeClusterRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeClusterResponse
}
catch (ApiException<DescribeClusterError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DescribeClusterAsResult(new DescribeClusterRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterRequest](src/AmazonEks/Requests/Clusters/DescribeClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterResponse](src/AmazonEks/Models/DescribeClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterError](src/AmazonEks/Errors/DescribeClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterResponse, DescribeClusterError&gt;&gt; DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersResponse&gt; ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Amazon EKS clusters in your Amazon Web Services account in the specified Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListClusters(new ListClustersRequest());
    // TODO: Handle 'response' of type ListClustersResponse
}
catch (ApiException<ListClustersError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClustersAsResult(new ListClustersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClustersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersRequest](src/AmazonEks/Requests/Clusters/ListClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersResponse](src/AmazonEks/Models/ListClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonEks/Errors/ListClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClustersResponse, ListClustersError&gt;&gt; ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EksAnywhereSubscriptions

> Source: [EksAnywhereSubscriptions](src/AmazonEks/Api/EksAnywhereSubscriptions.cs)

<details>
<summary><code>Task&lt;CreateEksAnywhereSubscriptionResponse&gt; CreateEksAnywhereSubscription(CreateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an EKS Anywhere subscription. When a subscription is created, it is a contract agreement for the length of the term specified in the request. Licenses that are used to validate support are provisioned in Amazon Web Services License Manager and the caller account is granted access to EKS Anywhere Curated Packages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EksAnywhereSubscriptions.CreateEksAnywhereSubscription(
        new CreateEksAnywhereSubscriptionRequest());
    // TODO: Handle 'response' of type CreateEksAnywhereSubscriptionResponse
}
catch (ApiException<CreateEksAnywhereSubscriptionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EksAnywhereSubscriptions.CreateEksAnywhereSubscriptionAsResult(
    new CreateEksAnywhereSubscriptionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateEksAnywhereSubscriptionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEksAnywhereSubscriptionRequest](src/AmazonEks/Requests/EksAnywhereSubscriptions/CreateEksAnywhereSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEksAnywhereSubscriptionResponse](src/AmazonEks/Models/CreateEksAnywhereSubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateEksAnywhereSubscriptionError](src/AmazonEks/Errors/CreateEksAnywhereSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateEksAnywhereSubscriptionResponse, CreateEksAnywhereSubscriptionError&gt;&gt; CreateEksAnywhereSubscriptionAsResult(CreateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteEksAnywhereSubscriptionResponse&gt; DeleteEksAnywhereSubscription(DeleteEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an expired or inactive subscription. Deleting inactive subscriptions removes them from the Amazon Web Services Management Console view and from list/describe API responses. Subscriptions can only be cancelled within 7 days of creation and are cancelled by creating a ticket in the Amazon Web Services Support Center.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EksAnywhereSubscriptions.DeleteEksAnywhereSubscription(
        new DeleteEksAnywhereSubscriptionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DeleteEksAnywhereSubscriptionResponse
}
catch (ApiException<DeleteEksAnywhereSubscriptionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EksAnywhereSubscriptions.DeleteEksAnywhereSubscriptionAsResult(
    new DeleteEksAnywhereSubscriptionRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteEksAnywhereSubscriptionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEksAnywhereSubscriptionRequest](src/AmazonEks/Requests/EksAnywhereSubscriptions/DeleteEksAnywhereSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteEksAnywhereSubscriptionResponse](src/AmazonEks/Models/DeleteEksAnywhereSubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteEksAnywhereSubscriptionError](src/AmazonEks/Errors/DeleteEksAnywhereSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteEksAnywhereSubscriptionResponse, DeleteEksAnywhereSubscriptionError&gt;&gt; DeleteEksAnywhereSubscriptionAsResult(DeleteEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeEksAnywhereSubscriptionResponse&gt; DescribeEksAnywhereSubscription(DescribeEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns descriptive information about a subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EksAnywhereSubscriptions.DescribeEksAnywhereSubscription(
        new DescribeEksAnywhereSubscriptionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DescribeEksAnywhereSubscriptionResponse
}
catch (ApiException<DescribeEksAnywhereSubscriptionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EksAnywhereSubscriptions.DescribeEksAnywhereSubscriptionAsResult(
    new DescribeEksAnywhereSubscriptionRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeEksAnywhereSubscriptionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEksAnywhereSubscriptionRequest](src/AmazonEks/Requests/EksAnywhereSubscriptions/DescribeEksAnywhereSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeEksAnywhereSubscriptionResponse](src/AmazonEks/Models/DescribeEksAnywhereSubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeEksAnywhereSubscriptionError](src/AmazonEks/Errors/DescribeEksAnywhereSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeEksAnywhereSubscriptionResponse, DescribeEksAnywhereSubscriptionError&gt;&gt; DescribeEksAnywhereSubscriptionAsResult(DescribeEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEksAnywhereSubscriptionsResponse&gt; ListEksAnywhereSubscriptions(ListEksAnywhereSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the full description of the subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EksAnywhereSubscriptions.ListEksAnywhereSubscriptions(
        new ListEksAnywhereSubscriptionsRequest());
    // TODO: Handle 'response' of type ListEksAnywhereSubscriptionsResponse
}
catch (ApiException<ListEksAnywhereSubscriptionsError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EksAnywhereSubscriptions.ListEksAnywhereSubscriptionsAsResult(
    new ListEksAnywhereSubscriptionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEksAnywhereSubscriptionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEksAnywhereSubscriptionsRequest](src/AmazonEks/Requests/EksAnywhereSubscriptions/ListEksAnywhereSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEksAnywhereSubscriptionsResponse](src/AmazonEks/Models/ListEksAnywhereSubscriptionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListEksAnywhereSubscriptionsError](src/AmazonEks/Errors/ListEksAnywhereSubscriptionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEksAnywhereSubscriptionsResponse, ListEksAnywhereSubscriptionsError&gt;&gt; ListEksAnywhereSubscriptionsAsResult(ListEksAnywhereSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEksAnywhereSubscriptionResponse&gt; UpdateEksAnywhereSubscription(UpdateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an EKS Anywhere Subscription. Only auto renewal and tags can be updated after subscription creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EksAnywhereSubscriptions.UpdateEksAnywhereSubscription(
        new UpdateEksAnywhereSubscriptionRequest { Id = "some example string" });
    // TODO: Handle 'response' of type UpdateEksAnywhereSubscriptionResponse
}
catch (ApiException<UpdateEksAnywhereSubscriptionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EksAnywhereSubscriptions.UpdateEksAnywhereSubscriptionAsResult(
    new UpdateEksAnywhereSubscriptionRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateEksAnywhereSubscriptionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEksAnywhereSubscriptionRequest](src/AmazonEks/Requests/EksAnywhereSubscriptions/UpdateEksAnywhereSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEksAnywhereSubscriptionResponse](src/AmazonEks/Models/UpdateEksAnywhereSubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateEksAnywhereSubscriptionError](src/AmazonEks/Errors/UpdateEksAnywhereSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateEksAnywhereSubscriptionResponse, UpdateEksAnywhereSubscriptionError&gt;&gt; UpdateEksAnywhereSubscriptionAsResult(UpdateEksAnywhereSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FargateProfiles

> Source: [FargateProfiles](src/AmazonEks/Api/FargateProfiles.cs)

<details>
<summary><code>Task&lt;CreateFargateProfileResponse&gt; CreateFargateProfile(CreateFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Fargate profile for your Amazon EKS cluster. You must have at least one Fargate profile in a cluster to be able to run pods on Fargate. The Fargate profile allows an administrator to declare which pods run on Fargate and specify which pods run on which Fargate profile. This declaration is done through the profile's selectors. Each profile can have up to five selectors that contain a namespace and labels. A namespace is required for every selector. The label field consists of multiple optional key-value pairs. Pods that match the selectors are scheduled on Fargate. If a to-be-scheduled pod matches any of the selectors in the Fargate profile, then that pod is run on Fargate. When you create a Fargate profile, you must specify a pod execution role to use with the pods that are scheduled with the profile. This role is added to the cluster's Kubernetes Role Based Access Control (RBAC) for authorization so that the kubelet that is running on the Fargate infrastructure can register with your Amazon EKS cluster so that it can appear in your cluster as a node. The pod execution role also provides IAM permissions to the Fargate infrastructure to allow read access to Amazon ECR ima

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FargateProfiles.CreateFargateProfile(new CreateFargateProfileRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type CreateFargateProfileResponse
}
catch (ApiException<CreateFargateProfileError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FargateProfiles.CreateFargateProfileAsResult(new CreateFargateProfileRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFargateProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFargateProfileRequest](src/AmazonEks/Requests/FargateProfiles/CreateFargateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFargateProfileResponse](src/AmazonEks/Models/CreateFargateProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateFargateProfileError](src/AmazonEks/Errors/CreateFargateProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFargateProfileResponse, CreateFargateProfileError&gt;&gt; CreateFargateProfileAsResult(CreateFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFargateProfileResponse&gt; DeleteFargateProfile(DeleteFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Fargate profile. When you delete a Fargate profile, any Pod running on Fargate that was created with the profile is deleted. If the Pod matches another Fargate profile, then it is scheduled on Fargate with that profile. If it no longer matches any Fargate profiles, then it's not scheduled on Fargate and may remain in a pending state. Only one Fargate profile in a cluster can be in the DELETING status at a time. You must wait for a Fargate profile to finish deleting before you can delete any other profiles in that cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FargateProfiles.DeleteFargateProfile(new DeleteFargateProfileRequest
    {
        ClusterName = "some example string",
        FargateProfileName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteFargateProfileResponse
}
catch (ApiException<DeleteFargateProfileError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FargateProfiles.DeleteFargateProfileAsResult(new DeleteFargateProfileRequest
{
    ClusterName = "some example string",
    FargateProfileName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteFargateProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFargateProfileRequest](src/AmazonEks/Requests/FargateProfiles/DeleteFargateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFargateProfileResponse](src/AmazonEks/Models/DeleteFargateProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteFargateProfileError](src/AmazonEks/Errors/DeleteFargateProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteFargateProfileResponse, DeleteFargateProfileError&gt;&gt; DeleteFargateProfileAsResult(DeleteFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFargateProfileResponse&gt; DescribeFargateProfile(DescribeFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an Fargate profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FargateProfiles.DescribeFargateProfile(new DescribeFargateProfileRequest
    {
        ClusterName = "some example string",
        FargateProfileName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeFargateProfileResponse
}
catch (ApiException<DescribeFargateProfileError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FargateProfiles.DescribeFargateProfileAsResult(new DescribeFargateProfileRequest
{
    ClusterName = "some example string",
    FargateProfileName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFargateProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFargateProfileRequest](src/AmazonEks/Requests/FargateProfiles/DescribeFargateProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFargateProfileResponse](src/AmazonEks/Models/DescribeFargateProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeFargateProfileError](src/AmazonEks/Errors/DescribeFargateProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFargateProfileResponse, DescribeFargateProfileError&gt;&gt; DescribeFargateProfileAsResult(DescribeFargateProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFargateProfilesResponse&gt; ListFargateProfiles(ListFargateProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Fargate profiles associated with the specified cluster in your Amazon Web Services account in the specified Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FargateProfiles.ListFargateProfiles(new ListFargateProfilesRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListFargateProfilesResponse
}
catch (ApiException<ListFargateProfilesError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FargateProfiles.ListFargateProfilesAsResult(new ListFargateProfilesRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFargateProfilesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFargateProfilesRequest](src/AmazonEks/Requests/FargateProfiles/ListFargateProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFargateProfilesResponse](src/AmazonEks/Models/ListFargateProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListFargateProfilesError](src/AmazonEks/Errors/ListFargateProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFargateProfilesResponse, ListFargateProfilesError&gt;&gt; ListFargateProfilesAsResult(ListFargateProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IdentityProviderConfigs

> Source: [IdentityProviderConfigs](src/AmazonEks/Api/IdentityProviderConfigs.cs)

<details>
<summary><code>Task&lt;AssociateIdentityProviderConfigResponse&gt; AssociateIdentityProviderConfig(AssociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an identity provider configuration to a cluster. If you want to authenticate identities using an identity provider, you can create an identity provider configuration and associate it to your cluster. After configuring authentication to your cluster you can create Kubernetes Role and ClusterRole objects, assign permissions to them, and then bind them to the identities using Kubernetes RoleBinding and ClusterRoleBinding objects. For more information see Using RBAC Authorization in the Kubernetes documentation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IdentityProviderConfigs.AssociateIdentityProviderConfig(
        new AssociateIdentityProviderConfigRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type AssociateIdentityProviderConfigResponse
}
catch (ApiException<AssociateIdentityProviderConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IdentityProviderConfigs.AssociateIdentityProviderConfigAsResult(
    new AssociateIdentityProviderConfigRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateIdentityProviderConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateIdentityProviderConfigRequest](src/AmazonEks/Requests/IdentityProviderConfigs/AssociateIdentityProviderConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateIdentityProviderConfigResponse](src/AmazonEks/Models/AssociateIdentityProviderConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[AssociateIdentityProviderConfigError](src/AmazonEks/Errors/AssociateIdentityProviderConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateIdentityProviderConfigResponse, AssociateIdentityProviderConfigError&gt;&gt; AssociateIdentityProviderConfigAsResult(AssociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeIdentityProviderConfigResponse&gt; DescribeIdentityProviderConfig(DescribeIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an identity provider configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IdentityProviderConfigs.DescribeIdentityProviderConfig(
        new DescribeIdentityProviderConfigRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type DescribeIdentityProviderConfigResponse
}
catch (ApiException<DescribeIdentityProviderConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IdentityProviderConfigs.DescribeIdentityProviderConfigAsResult(
    new DescribeIdentityProviderConfigRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeIdentityProviderConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityProviderConfigRequest](src/AmazonEks/Requests/IdentityProviderConfigs/DescribeIdentityProviderConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeIdentityProviderConfigResponse](src/AmazonEks/Models/DescribeIdentityProviderConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityProviderConfigError](src/AmazonEks/Errors/DescribeIdentityProviderConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeIdentityProviderConfigResponse, DescribeIdentityProviderConfigError&gt;&gt; DescribeIdentityProviderConfigAsResult(DescribeIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisassociateIdentityProviderConfigResponse&gt; DisassociateIdentityProviderConfig(DisassociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an identity provider configuration from a cluster. If you disassociate an identity provider from your cluster, users included in the provider can no longer access the cluster. However, you can still access the cluster with IAM principals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IdentityProviderConfigs.DisassociateIdentityProviderConfig(
        new DisassociateIdentityProviderConfigRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type DisassociateIdentityProviderConfigResponse
}
catch (ApiException<DisassociateIdentityProviderConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IdentityProviderConfigs.DisassociateIdentityProviderConfigAsResult(
    new DisassociateIdentityProviderConfigRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisassociateIdentityProviderConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateIdentityProviderConfigRequest](src/AmazonEks/Requests/IdentityProviderConfigs/DisassociateIdentityProviderConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisassociateIdentityProviderConfigResponse](src/AmazonEks/Models/DisassociateIdentityProviderConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DisassociateIdentityProviderConfigError](src/AmazonEks/Errors/DisassociateIdentityProviderConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisassociateIdentityProviderConfigResponse, DisassociateIdentityProviderConfigError&gt;&gt; DisassociateIdentityProviderConfigAsResult(DisassociateIdentityProviderConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdentityProviderConfigsResponse&gt; ListIdentityProviderConfigs(ListIdentityProviderConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the identity provider configurations for your cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IdentityProviderConfigs.ListIdentityProviderConfigs(
        new ListIdentityProviderConfigsRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type ListIdentityProviderConfigsResponse
}
catch (ApiException<ListIdentityProviderConfigsError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IdentityProviderConfigs.ListIdentityProviderConfigsAsResult(
    new ListIdentityProviderConfigsRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListIdentityProviderConfigsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentityProviderConfigsRequest](src/AmazonEks/Requests/IdentityProviderConfigs/ListIdentityProviderConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdentityProviderConfigsResponse](src/AmazonEks/Models/ListIdentityProviderConfigsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListIdentityProviderConfigsError](src/AmazonEks/Errors/ListIdentityProviderConfigsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListIdentityProviderConfigsResponse, ListIdentityProviderConfigsError&gt;&gt; ListIdentityProviderConfigsAsResult(ListIdentityProviderConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NodeGroups

> Source: [NodeGroups](src/AmazonEks/Api/NodeGroups.cs)

<details>
<summary><code>Task&lt;CreateNodegroupResponse&gt; CreateNodegroup(CreateNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a managed node group for an Amazon EKS cluster. You can only create a node group for your cluster that is equal to the current Kubernetes version for the cluster. All node groups are created with the latest AMI release version for the respective minor Kubernetes version of the cluster, unless you deploy a custom AMI using a launch template. For later updates, you will only be able to update a node group using a launch template only if it was originally deployed with a launch template. Additionally, the launch template ID or name must match what was used when the node group was created. You can update the launch template version with necessary changes. For more information about using launch templates, see Customizing managed nodes with launch templates. An Amazon EKS managed node group is an Amazon EC2 Auto Scaling group and associated Amazon EC2 instances that are managed by Amazon Web Services for an Amazon EKS cluster. For more information, see Managed node groups in the Amazon EKS User Guide. Windows AMI types are only supported for commercial Amazon Web Services Regions that support Windows on Amazon EKS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NodeGroups.CreateNodegroup(new CreateNodegroupRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type CreateNodegroupResponse
}
catch (ApiException<CreateNodegroupError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NodeGroups.CreateNodegroupAsResult(new CreateNodegroupRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateNodegroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNodegroupRequest](src/AmazonEks/Requests/NodeGroups/CreateNodegroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateNodegroupResponse](src/AmazonEks/Models/CreateNodegroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreateNodegroupError](src/AmazonEks/Errors/CreateNodegroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateNodegroupResponse, CreateNodegroupError&gt;&gt; CreateNodegroupAsResult(CreateNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteNodegroupResponse&gt; DeleteNodegroup(DeleteNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a managed node group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NodeGroups.DeleteNodegroup(new DeleteNodegroupRequest
    {
        ClusterName = "some example string",
        NodegroupName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteNodegroupResponse
}
catch (ApiException<DeleteNodegroupError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NodeGroups.DeleteNodegroupAsResult(new DeleteNodegroupRequest
{
    ClusterName = "some example string",
    NodegroupName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteNodegroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNodegroupRequest](src/AmazonEks/Requests/NodeGroups/DeleteNodegroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteNodegroupResponse](src/AmazonEks/Models/DeleteNodegroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeleteNodegroupError](src/AmazonEks/Errors/DeleteNodegroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteNodegroupResponse, DeleteNodegroupError&gt;&gt; DeleteNodegroupAsResult(DeleteNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeNodegroupResponse&gt; DescribeNodegroup(DescribeNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a managed node group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NodeGroups.DescribeNodegroup(new DescribeNodegroupRequest
    {
        ClusterName = "some example string",
        NodegroupName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeNodegroupResponse
}
catch (ApiException<DescribeNodegroupError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NodeGroups.DescribeNodegroupAsResult(new DescribeNodegroupRequest
{
    ClusterName = "some example string",
    NodegroupName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeNodegroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeNodegroupRequest](src/AmazonEks/Requests/NodeGroups/DescribeNodegroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeNodegroupResponse](src/AmazonEks/Models/DescribeNodegroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeNodegroupError](src/AmazonEks/Errors/DescribeNodegroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeNodegroupResponse, DescribeNodegroupError&gt;&gt; DescribeNodegroupAsResult(DescribeNodegroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNodegroupsResponse&gt; ListNodegroups(ListNodegroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the managed node groups associated with the specified cluster in your Amazon Web Services account in the specified Amazon Web Services Region. Self-managed node groups aren't listed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NodeGroups.ListNodegroups(new ListNodegroupsRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListNodegroupsResponse
}
catch (ApiException<ListNodegroupsError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NodeGroups.ListNodegroupsAsResult(new ListNodegroupsRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListNodegroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListNodegroupsRequest](src/AmazonEks/Requests/NodeGroups/ListNodegroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNodegroupsResponse](src/AmazonEks/Models/ListNodegroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListNodegroupsError](src/AmazonEks/Errors/ListNodegroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListNodegroupsResponse, ListNodegroupsError&gt;&gt; ListNodegroupsAsResult(ListNodegroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEks/Api/Operations.cs)

<details>
<summary><code>Task&lt;ActivateCertificateAuthorityResponse&gt; ActivateCertificateAuthority(ActivateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates a successor certificate authority (CA) as the signing certificate authority for your cluster, completing a CA rotation. When you activate a successor CA, Amazon EKS promotes it to be the cluster's signer (its signingStatus becomes IN_USE) and the outgoing CA is retired (NOT_USED). The outgoing CA remains in the cluster's trust bundle but no longer signs certificates. The successor CA you activate must already be present on the cluster and fully distributed (its distributionStatus must be COMPLETE). This is an asynchronous operation that returns an update object you can track with DescribeUpdate . Before you activate the successor CA, make sure the worker nodes you manage and your external clients have been updated to trust it, so they maintain connectivity to the API server after activation. For a limited period after activation, CA rollback is available to revert to the outgoing CA if needed. If you don't activate the successor CA yourself, Amazon EKS activates it automatically as the expiration deadline approaches. For more information, see Rotate the Amazon EKS cluster certificate authority in the Amazon EKS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ActivateCertificateAuthority(new ActivateCertificateAuthorityRequest
    {
        ClusterName = "some example string",
        CertificateAuthorityId = "some example string",
    });
    // TODO: Handle 'response' of type ActivateCertificateAuthorityResponse
}
catch (ApiException<ActivateCertificateAuthorityError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ActivateCertificateAuthorityAsResult(new ActivateCertificateAuthorityRequest
{
    ClusterName = "some example string",
    CertificateAuthorityId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ActivateCertificateAuthorityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateCertificateAuthorityRequest](src/AmazonEks/Requests/Operations/ActivateCertificateAuthorityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActivateCertificateAuthorityResponse](src/AmazonEks/Models/ActivateCertificateAuthorityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ActivateCertificateAuthorityError](src/AmazonEks/Errors/ActivateCertificateAuthorityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ActivateCertificateAuthorityResponse, ActivateCertificateAuthorityError&gt;&gt; ActivateCertificateAuthorityAsResult(ActivateCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssociateEncryptionConfigResponse&gt; AssociateEncryptionConfig(AssociateEncryptionConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an encryption configuration to an existing cluster. Use this API to enable encryption on existing clusters that don't already have encryption enabled. This allows you to implement a defense-in-depth security strategy without migrating applications to new Amazon EKS clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateEncryptionConfig(new AssociateEncryptionConfigRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type AssociateEncryptionConfigResponse
}
catch (ApiException<AssociateEncryptionConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssociateEncryptionConfigAsResult(new AssociateEncryptionConfigRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssociateEncryptionConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateEncryptionConfigRequest](src/AmazonEks/Requests/Operations/AssociateEncryptionConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateEncryptionConfigResponse](src/AmazonEks/Models/AssociateEncryptionConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[AssociateEncryptionConfigError](src/AmazonEks/Errors/AssociateEncryptionConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssociateEncryptionConfigResponse, AssociateEncryptionConfigError&gt;&gt; AssociateEncryptionConfigAsResult(AssociateEncryptionConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeRoleForPodIdentityResponse&gt; AssumeRoleForPodIdentity(AssumeRoleForPodIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The Amazon EKS Auth API and the AssumeRoleForPodIdentity action are only used by the EKS Pod Identity Agent. We recommend that applications use the Amazon Web Services SDKs to connect to Amazon Web Services services; if credentials from an EKS Pod Identity association are available in the pod, the latest versions of the SDKs use them automatically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeRoleForPodIdentity(new AssumeRoleForPodIdentityRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type AssumeRoleForPodIdentityResponse
}
catch (ApiException<AssumeRoleForPodIdentityError> ex)
{
    if (ex.Error.TryGetEksAuthAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type EksAuthAccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeRoleForPodIdentityAsResult(new AssumeRoleForPodIdentityRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeRoleForPodIdentityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetEksAuthAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type EksAuthAccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeRoleForPodIdentityRequest](src/AmazonEks/Requests/Operations/AssumeRoleForPodIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeRoleForPodIdentityResponse](src/AmazonEks/Models/AssumeRoleForPodIdentityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[AssumeRoleForPodIdentityError](src/AmazonEks/Errors/AssumeRoleForPodIdentityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeRoleForPodIdentityResponse, AssumeRoleForPodIdentityError&gt;&gt; AssumeRoleForPodIdentityAsResult(AssumeRoleForPodIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelUpdateResponse&gt; CancelUpdate(CancelUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress update to an Amazon EKS cluster on a best-effort basis. Cancellation is only performed if the update can be cancelled. Currently, this is supported for VersionRollback update types on EKS Auto Mode clusters when nodes are rolling back. A successful cancellation stops the node rollback. After cancellation, nodes converge to the current cluster version honoring configured disruption controls. If the control plane rollback has already begun, the cancellation request fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelUpdate(new CancelUpdateRequest
    {
        Name = "some example string",
        UpdateId = "some example string",
    });
    // TODO: Handle 'response' of type CancelUpdateResponse
}
catch (ApiException<CancelUpdateError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CancelUpdateAsResult(new CancelUpdateRequest
{
    Name = "some example string",
    UpdateId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelUpdateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelUpdateRequest](src/AmazonEks/Requests/Operations/CancelUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelUpdateResponse](src/AmazonEks/Models/CancelUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CancelUpdateError](src/AmazonEks/Errors/CancelUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelUpdateResponse, CancelUpdateError&gt;&gt; CancelUpdateAsResult(CancelUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeregisterClusterResponse&gt; DeregisterCluster(DeregisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters a connected cluster to remove it from the Amazon EKS control plane. A connected cluster is a Kubernetes cluster that you've connected to your control plane using the Amazon EKS Connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeregisterCluster(new DeregisterClusterRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeregisterClusterResponse
}
catch (ApiException<DeregisterClusterError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeregisterClusterAsResult(new DeregisterClusterRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterClusterRequest](src/AmazonEks/Requests/Operations/DeregisterClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterClusterResponse](src/AmazonEks/Models/DeregisterClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeregisterClusterError](src/AmazonEks/Errors/DeregisterClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterClusterResponse, DeregisterClusterError&gt;&gt; DeregisterClusterAsResult(DeregisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeClusterVersionsResponse&gt; DescribeClusterVersions(DescribeClusterVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists available Kubernetes versions for Amazon EKS clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeClusterVersions(new DescribeClusterVersionsRequest());
    // TODO: Handle 'response' of type DescribeClusterVersionsResponse
}
catch (ApiException<DescribeClusterVersionsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeClusterVersionsAsResult(new DescribeClusterVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeClusterVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClusterVersionsRequest](src/AmazonEks/Requests/Operations/DescribeClusterVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeClusterVersionsResponse](src/AmazonEks/Models/DescribeClusterVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeClusterVersionsError](src/AmazonEks/Errors/DescribeClusterVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeClusterVersionsResponse, DescribeClusterVersionsError&gt;&gt; DescribeClusterVersionsAsResult(DescribeClusterVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInsightResponse&gt; DescribeInsight(DescribeInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about an insight that you specify using its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeInsight(new DescribeInsightRequest
    {
        ClusterName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DescribeInsightResponse
}
catch (ApiException<DescribeInsightError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeInsightAsResult(new DescribeInsightRequest
{
    ClusterName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeInsightResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInsightRequest](src/AmazonEks/Requests/Operations/DescribeInsightRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInsightResponse](src/AmazonEks/Models/DescribeInsightResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeInsightError](src/AmazonEks/Errors/DescribeInsightError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeInsightResponse, DescribeInsightError&gt;&gt; DescribeInsightAsResult(DescribeInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInsightsRefreshResponse&gt; DescribeInsightsRefresh(DescribeInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the status of the latest on-demand cluster insights refresh operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeInsightsRefresh(new DescribeInsightsRefreshRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeInsightsRefreshResponse
}
catch (ApiException<DescribeInsightsRefreshError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeInsightsRefreshAsResult(new DescribeInsightsRefreshRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeInsightsRefreshResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInsightsRefreshRequest](src/AmazonEks/Requests/Operations/DescribeInsightsRefreshRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInsightsRefreshResponse](src/AmazonEks/Models/DescribeInsightsRefreshResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeInsightsRefreshError](src/AmazonEks/Errors/DescribeInsightsRefreshError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeInsightsRefreshResponse, DescribeInsightsRefreshError&gt;&gt; DescribeInsightsRefreshAsResult(DescribeInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInsightsResponse&gt; ListInsights(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all insights checked for against the specified cluster. You can filter which insights are returned by category, associated Kubernetes version, and status. The default filter lists all categories and every status. The following lists the available categories: UPGRADE_READINESS: Amazon EKS identifies issues that could impact your ability to upgrade to new versions of Kubernetes. These are called upgrade insights. MISCONFIGURATION: Amazon EKS identifies misconfiguration in your EKS Hybrid Nodes setup that could impair functionality of your cluster or workloads. These are called configuration insights.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListInsights(new ListInsightsRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type ListInsightsResponse
}
catch (ApiException<ListInsightsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListInsightsAsResult(new ListInsightsRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInsightsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInsightsRequest](src/AmazonEks/Requests/Operations/ListInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInsightsResponse](src/AmazonEks/Models/ListInsightsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListInsightsError](src/AmazonEks/Errors/ListInsightsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInsightsResponse, ListInsightsError&gt;&gt; ListInsightsAsResult(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterClusterResponse&gt; RegisterCluster(RegisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Connects a Kubernetes cluster to the Amazon EKS control plane. Any Kubernetes cluster can be connected to the Amazon EKS control plane to view current information about the cluster and its nodes. Cluster connection requires two steps. First, send a RegisterClusterRequest to add it to the Amazon EKS control plane. Second, a Manifest containing the activationID and activationCode must be applied to the Kubernetes cluster through it's native provider to provide visibility. After the manifest is updated and applied, the connected cluster is visible to the Amazon EKS control plane. If the manifest isn't applied within three days, the connected cluster will no longer be visible and must be deregistered using DeregisterCluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RegisterCluster(new RegisterClusterRequest());
    // TODO: Handle 'response' of type RegisterClusterResponse
}
catch (ApiException<RegisterClusterError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RegisterClusterAsResult(new RegisterClusterRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterClusterResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterClusterRequest](src/AmazonEks/Requests/Operations/RegisterClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterClusterResponse](src/AmazonEks/Models/RegisterClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[RegisterClusterError](src/AmazonEks/Errors/RegisterClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterClusterResponse, RegisterClusterError&gt;&gt; RegisterClusterAsResult(RegisterClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartInsightsRefreshResponse&gt; StartInsightsRefresh(StartInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates an on-demand refresh operation for cluster insights, getting the latest analysis outside of the standard refresh schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartInsightsRefresh(new StartInsightsRefreshRequest
    {
        ClusterName = "some example string",
    });
    // TODO: Handle 'response' of type StartInsightsRefreshResponse
}
catch (ApiException<StartInsightsRefreshError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartInsightsRefreshAsResult(new StartInsightsRefreshRequest
{
    ClusterName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartInsightsRefreshResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartInsightsRefreshRequest](src/AmazonEks/Requests/Operations/StartInsightsRefreshRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartInsightsRefreshResponse](src/AmazonEks/Models/StartInsightsRefreshResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[StartInsightsRefreshError](src/AmazonEks/Errors/StartInsightsRefreshError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartInsightsRefreshResponse, StartInsightsRefreshError&gt;&gt; StartInsightsRefreshAsResult(StartInsightsRefreshRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAddonResponse&gt; UpdateAddon(UpdateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EKS add-on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateAddon(new UpdateAddonRequest
    {
        ClusterName = "some example string",
        AddonName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAddonResponse
}
catch (ApiException<UpdateAddonError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateAddonAsResult(new UpdateAddonRequest
{
    ClusterName = "some example string",
    AddonName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAddonResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAddonRequest](src/AmazonEks/Requests/Operations/UpdateAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAddonResponse](src/AmazonEks/Models/UpdateAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateAddonError](src/AmazonEks/Errors/UpdateAddonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAddonResponse, UpdateAddonError&gt;&gt; UpdateAddonAsResult(UpdateAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterConfigResponse&gt; UpdateClusterConfig(UpdateClusterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EKS cluster configuration. Your cluster continues to function during the update. The response output includes an update ID that you can use to track the status of your cluster update with DescribeUpdate. You can use this operation to do the following actions: You can use this API operation to enable or disable exporting the Kubernetes control plane logs for your cluster to CloudWatch Logs. By default, cluster control plane logs aren't exported to CloudWatch Logs. For more information, see Amazon EKS Cluster control plane logs in the Amazon EKS User Guide . CloudWatch Logs ingestion, archive storage, and data scanning rates apply to exported control plane logs. For more information, see CloudWatch Pricing. You can also use this API operation to enable or disable public and private access to your cluster's Kubernetes API server endpoint. By default, public access is enabled, and private access is disabled. For more information, see Cluster API server endpoint in the Amazon EKS User Guide . You can also use this API operation to choose different subnets and security groups for the cluster. You must specify at least two subnets that are in different Availability Zones

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateClusterConfig(new UpdateClusterConfigRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterConfigResponse
}
catch (ApiException<UpdateClusterConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateClusterConfigAsResult(new UpdateClusterConfigRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterConfigRequest](src/AmazonEks/Requests/Operations/UpdateClusterConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterConfigResponse](src/AmazonEks/Models/UpdateClusterConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterConfigError](src/AmazonEks/Errors/UpdateClusterConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterConfigResponse, UpdateClusterConfigError&gt;&gt; UpdateClusterConfigAsResult(UpdateClusterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateNodegroupConfigResponse&gt; UpdateNodegroupConfig(UpdateNodegroupConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EKS managed node group configuration. Your node group continues to function during the update. The response output includes an update ID that you can use to track the status of your node group update with the DescribeUpdate API operation. You can update the Kubernetes labels and taints for a node group and the scaling and version update configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateNodegroupConfig(new UpdateNodegroupConfigRequest
    {
        ClusterName = "some example string",
        NodegroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateNodegroupConfigResponse
}
catch (ApiException<UpdateNodegroupConfigError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateNodegroupConfigAsResult(new UpdateNodegroupConfigRequest
{
    ClusterName = "some example string",
    NodegroupName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateNodegroupConfigResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNodegroupConfigRequest](src/AmazonEks/Requests/Operations/UpdateNodegroupConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateNodegroupConfigResponse](src/AmazonEks/Models/UpdateNodegroupConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateNodegroupConfigError](src/AmazonEks/Errors/UpdateNodegroupConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateNodegroupConfigResponse, UpdateNodegroupConfigError&gt;&gt; UpdateNodegroupConfigAsResult(UpdateNodegroupConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateNodegroupVersionResponse&gt; UpdateNodegroupVersion(UpdateNodegroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Kubernetes version or AMI version of an Amazon EKS managed node group. You can update a node group using a launch template only if the node group was originally deployed with a launch template. Additionally, the launch template ID or name must match what was used when the node group was created. You can update the launch template version with necessary changes. If you need to update a custom AMI in a node group that was deployed with a launch template, then update your custom AMI, specify the new ID in a new version of the launch template, and then update the node group to the new version of the launch template. If you update without a launch template, then you can update to the latest available AMI version of a node group's current Kubernetes version by not specifying a Kubernetes version in the request. You can update to the latest AMI version of your cluster's current Kubernetes version by specifying your cluster's Kubernetes version in the request. For information about Linux versions, see Amazon EKS optimized Amazon Linux AMI versions in the Amazon EKS User Guide. For information about Windows versions, see Amazon EKS optimized Windows AMI versions in the Amazon EK

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateNodegroupVersion(new UpdateNodegroupVersionRequest
    {
        ClusterName = "some example string",
        NodegroupName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateNodegroupVersionResponse
}
catch (ApiException<UpdateNodegroupVersionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateNodegroupVersionAsResult(new UpdateNodegroupVersionRequest
{
    ClusterName = "some example string",
    NodegroupName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateNodegroupVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateNodegroupVersionRequest](src/AmazonEks/Requests/Operations/UpdateNodegroupVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateNodegroupVersionResponse](src/AmazonEks/Models/UpdateNodegroupVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateNodegroupVersionError](src/AmazonEks/Errors/UpdateNodegroupVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateNodegroupVersionResponse, UpdateNodegroupVersionError&gt;&gt; UpdateNodegroupVersionAsResult(UpdateNodegroupVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PodIdentityAssociations

> Source: [PodIdentityAssociations](src/AmazonEks/Api/PodIdentityAssociations.cs)

<details>
<summary><code>Task&lt;CreatePodIdentityAssociationResponse&gt; CreatePodIdentityAssociation(CreatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an EKS Pod Identity association between a service account in an Amazon EKS cluster and an IAM role with EKS Pod Identity. Use EKS Pod Identity to give temporary IAM credentials to Pods and the credentials are rotated automatically. Amazon EKS Pod Identity associations provide the ability to manage credentials for your applications, similar to the way that Amazon EC2 instance profiles provide credentials to Amazon EC2 instances. If a Pod uses a service account that has an association, Amazon EKS sets environment variables in the containers of the Pod. The environment variables configure the Amazon Web Services SDKs, including the Command Line Interface, to use the EKS Pod Identity credentials. EKS Pod Identity is a simpler method than IAM roles for service accounts, as this method doesn't use OIDC identity providers. Additionally, you can configure a role for EKS Pod Identity once, and reuse it across clusters. Similar to Amazon Web Services IAM behavior, EKS Pod Identity associations are eventually consistent, and may take several seconds to be effective after the initial API call returns successfully. You must design your applications to account for these potential delays.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PodIdentityAssociations.CreatePodIdentityAssociation(
        new CreatePodIdentityAssociationRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type CreatePodIdentityAssociationResponse
}
catch (ApiException<CreatePodIdentityAssociationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PodIdentityAssociations.CreatePodIdentityAssociationAsResult(
    new CreatePodIdentityAssociationRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatePodIdentityAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePodIdentityAssociationRequest](src/AmazonEks/Requests/PodIdentityAssociations/CreatePodIdentityAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePodIdentityAssociationResponse](src/AmazonEks/Models/CreatePodIdentityAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[CreatePodIdentityAssociationError](src/AmazonEks/Errors/CreatePodIdentityAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatePodIdentityAssociationResponse, CreatePodIdentityAssociationError&gt;&gt; CreatePodIdentityAssociationAsResult(CreatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePodIdentityAssociationResponse&gt; DeletePodIdentityAssociation(DeletePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a EKS Pod Identity association. The temporary Amazon Web Services credentials from the previous IAM role session might still be valid until the session expiry. If you need to immediately revoke the temporary session credentials, then go to the role in the IAM console.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PodIdentityAssociations.DeletePodIdentityAssociation(
        new DeletePodIdentityAssociationRequest
        {
            ClusterName = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type DeletePodIdentityAssociationResponse
}
catch (ApiException<DeletePodIdentityAssociationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PodIdentityAssociations.DeletePodIdentityAssociationAsResult(
    new DeletePodIdentityAssociationRequest
    {
        ClusterName = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeletePodIdentityAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePodIdentityAssociationRequest](src/AmazonEks/Requests/PodIdentityAssociations/DeletePodIdentityAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePodIdentityAssociationResponse](src/AmazonEks/Models/DeletePodIdentityAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DeletePodIdentityAssociationError](src/AmazonEks/Errors/DeletePodIdentityAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeletePodIdentityAssociationResponse, DeletePodIdentityAssociationError&gt;&gt; DeletePodIdentityAssociationAsResult(DeletePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePodIdentityAssociationResponse&gt; DescribePodIdentityAssociation(DescribePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns descriptive information about an EKS Pod Identity association. This action requires the ID of the association. You can get the ID from the response to the CreatePodIdentityAssocation for newly created associations. Or, you can list the IDs for associations with ListPodIdentityAssociations and filter the list by namespace or service account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PodIdentityAssociations.DescribePodIdentityAssociation(
        new DescribePodIdentityAssociationRequest
        {
            ClusterName = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type DescribePodIdentityAssociationResponse
}
catch (ApiException<DescribePodIdentityAssociationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PodIdentityAssociations.DescribePodIdentityAssociationAsResult(
    new DescribePodIdentityAssociationRequest
    {
        ClusterName = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribePodIdentityAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePodIdentityAssociationRequest](src/AmazonEks/Requests/PodIdentityAssociations/DescribePodIdentityAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePodIdentityAssociationResponse](src/AmazonEks/Models/DescribePodIdentityAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribePodIdentityAssociationError](src/AmazonEks/Errors/DescribePodIdentityAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribePodIdentityAssociationResponse, DescribePodIdentityAssociationError&gt;&gt; DescribePodIdentityAssociationAsResult(DescribePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPodIdentityAssociationsResponse&gt; ListPodIdentityAssociations(ListPodIdentityAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the EKS Pod Identity associations in a cluster. You can filter the list by the namespace that the association is in or the service account that the association uses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PodIdentityAssociations.ListPodIdentityAssociations(
        new ListPodIdentityAssociationsRequest { ClusterName = "some example string" });
    // TODO: Handle 'response' of type ListPodIdentityAssociationsResponse
}
catch (ApiException<ListPodIdentityAssociationsError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PodIdentityAssociations.ListPodIdentityAssociationsAsResult(
    new ListPodIdentityAssociationsRequest { ClusterName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPodIdentityAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPodIdentityAssociationsRequest](src/AmazonEks/Requests/PodIdentityAssociations/ListPodIdentityAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPodIdentityAssociationsResponse](src/AmazonEks/Models/ListPodIdentityAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListPodIdentityAssociationsError](src/AmazonEks/Errors/ListPodIdentityAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPodIdentityAssociationsResponse, ListPodIdentityAssociationsError&gt;&gt; ListPodIdentityAssociationsAsResult(ListPodIdentityAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePodIdentityAssociationResponse&gt; UpdatePodIdentityAssociation(UpdatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a EKS Pod Identity association. In an update, you can change the IAM role, the target IAM role, or disableSessionTags. You must change at least one of these in an update. An association can't be moved between clusters, namespaces, or service accounts. If you need to edit the namespace or service account, you need to delete the association and then create a new association with your desired settings. Similar to Amazon Web Services IAM behavior, EKS Pod Identity associations are eventually consistent, and may take several seconds to be effective after the initial API call returns successfully. You must design your applications to account for these potential delays. We recommend that you don’t include association create/updates in the critical, high-availability code paths of your application. Instead, make changes in a separate initialization or setup routine that you run less frequently. You can set a target IAM role in the same or a different account for advanced scenarios. With a target role, EKS Pod Identity automatically performs two role assumptions in sequence: first assuming the role in the association that is in this account, then using those credentials to assume th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PodIdentityAssociations.UpdatePodIdentityAssociation(
        new UpdatePodIdentityAssociationRequest
        {
            ClusterName = "some example string",
            AssociationId = "some example string",
        });
    // TODO: Handle 'response' of type UpdatePodIdentityAssociationResponse
}
catch (ApiException<UpdatePodIdentityAssociationError> ex)
{
    if (ex.Error.TryGetInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PodIdentityAssociations.UpdatePodIdentityAssociationAsResult(
    new UpdatePodIdentityAssociationRequest
    {
        ClusterName = "some example string",
        AssociationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdatePodIdentityAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePodIdentityAssociationRequest](src/AmazonEks/Requests/PodIdentityAssociations/UpdatePodIdentityAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePodIdentityAssociationResponse](src/AmazonEks/Models/UpdatePodIdentityAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdatePodIdentityAssociationError](src/AmazonEks/Errors/UpdatePodIdentityAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdatePodIdentityAssociationResponse, UpdatePodIdentityAssociationError&gt;&gt; UpdatePodIdentityAssociationAsResult(UpdatePodIdentityAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonEks/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags for an Amazon EKS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonEks/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonEks/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEks/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to an Amazon EKS resource with the specified resourceArn. If existing tags on a resource are not specified in the request parameters, they aren't changed. When a resource is deleted, the tags associated with that resource are also deleted. Tags that you create for Amazon EKS resources don't propagate to any other resources associated with the cluster. For example, if you tag a cluster with this operation, that tag doesn't automatically propagate to the subnets and nodes associated with the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonEks/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEks/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from an Amazon EKS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonEks/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEks/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Updates

> Source: [Updates](src/AmazonEks/Api/Updates.cs)

<details>
<summary><code>Task&lt;DescribeUpdateResponse&gt; DescribeUpdate(DescribeUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an update to an Amazon EKS resource. When the status of the update is Successful, the update is complete. If an update fails, the status is Failed, and an error detail explains the reason for the failure.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Updates.DescribeUpdate(new DescribeUpdateRequest
    {
        Name = "some example string",
        UpdateId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeUpdateResponse
}
catch (ApiException<DescribeUpdateError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Updates.DescribeUpdateAsResult(new DescribeUpdateRequest
{
    Name = "some example string",
    UpdateId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeUpdateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUpdateRequest](src/AmazonEks/Requests/Updates/DescribeUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeUpdateResponse](src/AmazonEks/Models/DescribeUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[DescribeUpdateError](src/AmazonEks/Errors/DescribeUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeUpdateResponse, DescribeUpdateError&gt;&gt; DescribeUpdateAsResult(DescribeUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListUpdatesResponse&gt; ListUpdates(ListUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the updates associated with an Amazon EKS resource in your Amazon Web Services account, in the specified Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Updates.ListUpdates(new ListUpdatesRequest { Name = "some example string" });
    // TODO: Handle 'response' of type ListUpdatesResponse
}
catch (ApiException<ListUpdatesError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Updates.ListUpdatesAsResult(new ListUpdatesRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListUpdatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUpdatesRequest](src/AmazonEks/Requests/Updates/ListUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListUpdatesResponse](src/AmazonEks/Models/ListUpdatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[ListUpdatesError](src/AmazonEks/Errors/ListUpdatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListUpdatesResponse, ListUpdatesError&gt;&gt; ListUpdatesAsResult(ListUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi&gt; UpdateAddon2(UpdateAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EKS add-on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Updates.UpdateAddon2(new UpdateAddon2Request
    {
        ClusterName = "some example string",
        AddonName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi
}
catch (ApiException<UpdateAddon2Error> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Updates.UpdateAddon2AsResult(new UpdateAddon2Request
{
    ClusterName = "some example string",
    AddonName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAddon2Request](src/AmazonEks/Requests/Updates/UpdateAddon2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi](src/AmazonEks/Models/UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateAddon2Error](src/AmazonEks/Errors/UpdateAddon2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi, UpdateAddon2Error&gt;&gt; UpdateAddon2AsResult(UpdateAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterVersionResponse&gt; UpdateClusterVersion(UpdateClusterVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an Amazon EKS cluster to the specified Kubernetes version. Your cluster continues to function during the update. The response output includes an update ID that you can use to track the status of your cluster update with the DescribeUpdate API operation. Cluster updates are asynchronous, and they should finish within a few minutes. During an update, the cluster status moves to UPDATING (this status transition is eventually consistent). When the update is complete (either Failed or Successful), the cluster status moves to Active. If your cluster has managed node groups attached to it, all of your node groups' Kubernetes versions must match the cluster's Kubernetes version in order to update the cluster to a new Kubernetes version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Updates.UpdateClusterVersion(new UpdateClusterVersionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterVersionResponse
}
catch (ApiException<UpdateClusterVersionError> ex)
{
    if (ex.Error.TryGetClientException(out var error))
    {
        // TODO: Handle 'error' of type ClientException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Updates.UpdateClusterVersionAsResult(new UpdateClusterVersionRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetClientException(out var payload))
    {
        // TODO: Handle 'payload' of type ClientException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterVersionRequest](src/AmazonEks/Requests/Updates/UpdateClusterVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterVersionResponse](src/AmazonEks/Models/UpdateClusterVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEks/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterVersionError](src/AmazonEks/Errors/UpdateClusterVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterVersionResponse, UpdateClusterVersionError&gt;&gt; UpdateClusterVersionAsResult(UpdateClusterVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

