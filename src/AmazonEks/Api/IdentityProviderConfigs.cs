using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEks.Core;
using AmazonEks.Core.Exceptions;
using AmazonEks.Core.Models;
using AmazonEks.Core.Request;
using AmazonEks.Core.Response;
using AmazonEks.Errors;
using AmazonEks.Models;
using AmazonEks.Requests.IdentityProviderConfigs;

namespace AmazonEks.Api;

public sealed class IdentityProviderConfigs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal IdentityProviderConfigs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociateIdentityProviderConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateIdentityProviderConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an identity provider configuration to a cluster. If you want to authenticate identities using an identity provider, you can create an identity provider configuration and associate it to your cluster. After configuring authentication to your cluster you can create Kubernetes Role and ClusterRole objects, assign permissions to them, and then bind them to the identities using Kubernetes RoleBinding and ClusterRoleBinding objects. For more information see Using RBAC Authorization in the Kubernetes documentation.
    /// </remarks>
    public Task<AssociateIdentityProviderConfigResponse> AssociateIdentityProviderConfig(AssociateIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/associate"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateIdentityProviderConfigResponse>(),
            AssociateIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociateIdentityProviderConfigResponse"/> of <see cref="AssociateIdentityProviderConfigError"/> instance.</returns>
    /// <remarks>
    /// Associates an identity provider configuration to a cluster. If you want to authenticate identities using an identity provider, you can create an identity provider configuration and associate it to your cluster. After configuring authentication to your cluster you can create Kubernetes Role and ClusterRole objects, assign permissions to them, and then bind them to the identities using Kubernetes RoleBinding and ClusterRoleBinding objects. For more information see Using RBAC Authorization in the Kubernetes documentation.
    /// </remarks>
    public Task<ApiResult<AssociateIdentityProviderConfigResponse, AssociateIdentityProviderConfigError>> AssociateIdentityProviderConfigAsResult(AssociateIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/associate"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociateIdentityProviderConfigResponse>(),
            AssociateIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeIdentityProviderConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeIdentityProviderConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an identity provider configuration.
    /// </remarks>
    public Task<DescribeIdentityProviderConfigResponse> DescribeIdentityProviderConfig(DescribeIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/describe"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeIdentityProviderConfigResponse>(),
            DescribeIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeIdentityProviderConfigResponse"/> of <see cref="DescribeIdentityProviderConfigError"/> instance.</returns>
    /// <remarks>
    /// Describes an identity provider configuration.
    /// </remarks>
    public Task<ApiResult<DescribeIdentityProviderConfigResponse, DescribeIdentityProviderConfigError>> DescribeIdentityProviderConfigAsResult(DescribeIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/describe"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeIdentityProviderConfigResponse>(),
            DescribeIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisassociateIdentityProviderConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateIdentityProviderConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates an identity provider configuration from a cluster. If you disassociate an identity provider from your cluster, users included in the provider can no longer access the cluster. However, you can still access the cluster with IAM principals.
    /// </remarks>
    public Task<DisassociateIdentityProviderConfigResponse> DisassociateIdentityProviderConfig(DisassociateIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/disassociate"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisassociateIdentityProviderConfigResponse>(),
            DisassociateIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Identity Provider Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisassociateIdentityProviderConfigResponse"/> of <see cref="DisassociateIdentityProviderConfigError"/> instance.</returns>
    /// <remarks>
    /// Disassociates an identity provider configuration from a cluster. If you disassociate an identity provider from your cluster, users included in the provider can no longer access the cluster. However, you can still access the cluster with IAM principals.
    /// </remarks>
    public Task<ApiResult<DisassociateIdentityProviderConfigResponse, DisassociateIdentityProviderConfigError>> DisassociateIdentityProviderConfigAsResult(DisassociateIdentityProviderConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/identity-provider-configs/disassociate"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisassociateIdentityProviderConfigResponse>(),
            DisassociateIdentityProviderConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Identity Provider Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdentityProviderConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdentityProviderConfigsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the identity provider configurations for your cluster.
    /// </remarks>
    public Task<ListIdentityProviderConfigsResponse> ListIdentityProviderConfigs(ListIdentityProviderConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/identity-provider-configs"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdentityProviderConfigsResponse>(),
            ListIdentityProviderConfigsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Identity Provider Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListIdentityProviderConfigsResponse"/> of <see cref="ListIdentityProviderConfigsError"/> instance.</returns>
    /// <remarks>
    /// Lists the identity provider configurations for your cluster.
    /// </remarks>
    public Task<ApiResult<ListIdentityProviderConfigsResponse, ListIdentityProviderConfigsError>> ListIdentityProviderConfigsAsResult(ListIdentityProviderConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/identity-provider-configs"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdentityProviderConfigsResponse>(),
            ListIdentityProviderConfigsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
