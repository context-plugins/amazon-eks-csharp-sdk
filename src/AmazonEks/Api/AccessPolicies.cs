using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonEks.Core;
using AmazonEks.Core.Exceptions;
using AmazonEks.Core.Models;
using AmazonEks.Core.Request;
using AmazonEks.Core.Response;
using AmazonEks.Errors;
using AmazonEks.Models;
using AmazonEks.Requests.AccessPolicies;

namespace AmazonEks.Api;

public sealed class AccessPolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AccessPolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateAccessPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an access policy and its scope to an access entry. For more information about associating access policies, see Associating and disassociating access policies to and from access entries in the Amazon EKS User Guide.
    /// </remarks>
    public Task<AssociateAccessPolicyResponse> AssociateAccessPolicy(AssociateAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAccessPolicyResponse>(),
            AssociateAccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateAccessPolicyResponse"/> of <see cref="AssociateAccessPolicyError"/> instance.</returns>
    /// <remarks>
    /// Associates an access policy and its scope to an access entry. For more information about associating access policies, see Associating and disassociating access policies to and from access entries in the Amazon EKS User Guide.
    /// </remarks>
    public Task<ApiResult<AssociateAccessPolicyResponse, AssociateAccessPolicyError>> AssociateAccessPolicyAsResult(AssociateAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateAccessPolicyResponse>(),
            AssociateAccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates an access policy from an access entry.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateAccessPolicy(DisassociateAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies/{policyArn}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
                new TemplateParam("policyArn", request.PolicyArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateAccessPolicyError"/> instance.</returns>
    /// <remarks>
    /// Disassociates an access policy from an access entry.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAccessPolicyError>> DisassociateAccessPolicyAsResult(DisassociateAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies/{policyArn}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
                new TemplateParam("policyArn", request.PolicyArn),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAccessPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAccessPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccessPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the available access policies.
    /// </remarks>
    public Task<ListAccessPoliciesResponse> ListAccessPolicies(ListAccessPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/access-policies"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccessPoliciesResponse>(),
            ListAccessPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAccessPoliciesResponse"/> of <see cref="ListAccessPoliciesError"/> instance.</returns>
    /// <remarks>
    /// Lists the available access policies.
    /// </remarks>
    public Task<ApiResult<ListAccessPoliciesResponse, ListAccessPoliciesError>> ListAccessPoliciesAsResult(ListAccessPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/access-policies"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAccessPoliciesResponse>(),
            ListAccessPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Associated Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssociatedAccessPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssociatedAccessPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the access policies associated with an access entry.
    /// </remarks>
    public Task<ListAssociatedAccessPoliciesResponse> ListAssociatedAccessPolicies(ListAssociatedAccessPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssociatedAccessPoliciesResponse>(),
            ListAssociatedAccessPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Associated Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssociatedAccessPoliciesResponse"/> of <see cref="ListAssociatedAccessPoliciesError"/> instance.</returns>
    /// <remarks>
    /// Lists the access policies associated with an access entry.
    /// </remarks>
    public Task<ApiResult<ListAssociatedAccessPoliciesResponse, ListAssociatedAccessPoliciesError>> ListAssociatedAccessPoliciesAsResult(ListAssociatedAccessPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/access-entries/{principalArn}/access-policies"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("principalArn", request.PrincipalArn),
            ],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssociatedAccessPoliciesResponse>(),
            ListAssociatedAccessPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
