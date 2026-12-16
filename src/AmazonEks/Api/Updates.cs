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
using AmazonEks.Requests.Updates;

namespace AmazonEks.Api;

public sealed class Updates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Updates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an update to an Amazon EKS resource. When the status of the update is Successful, the update is complete. If an update fails, the status is Failed, and an error detail explains the reason for the failure.
    /// </remarks>
    public Task<DescribeUpdateResponse> DescribeUpdate(DescribeUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{name}/updates/{updateId}"),
            [new TemplateParam("name", request.Name), new TemplateParam("updateId", request.UpdateId)],
            [
                new Param("nodegroupName", request.NodegroupName),
                new Param("addonName", request.AddonName),
                new Param("capabilityName", request.CapabilityName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeUpdateResponse>(),
            DescribeUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeUpdateResponse"/> of <see cref="DescribeUpdateError"/> instance.</returns>
    /// <remarks>
    /// Describes an update to an Amazon EKS resource. When the status of the update is Successful, the update is complete. If an update fails, the status is Failed, and an error detail explains the reason for the failure.
    /// </remarks>
    public Task<ApiResult<DescribeUpdateResponse, DescribeUpdateError>> DescribeUpdateAsResult(DescribeUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{name}/updates/{updateId}"),
            [new TemplateParam("name", request.Name), new TemplateParam("updateId", request.UpdateId)],
            [
                new Param("nodegroupName", request.NodegroupName),
                new Param("addonName", request.AddonName),
                new Param("capabilityName", request.CapabilityName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeUpdateResponse>(),
            DescribeUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Updates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUpdatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUpdatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the updates associated with an Amazon EKS resource in your Amazon Web Services account, in the specified Amazon Web Services Region.
    /// </remarks>
    public Task<ListUpdatesResponse> ListUpdates(ListUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{name}/updates"),
            [new TemplateParam("name", request.Name)],
            [
                new Param("nodegroupName", request.NodegroupName),
                new Param("addonName", request.AddonName),
                new Param("capabilityName", request.CapabilityName),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUpdatesResponse>(),
            ListUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Updates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListUpdatesResponse"/> of <see cref="ListUpdatesError"/> instance.</returns>
    /// <remarks>
    /// Lists the updates associated with an Amazon EKS resource in your Amazon Web Services account, in the specified Amazon Web Services Region.
    /// </remarks>
    public Task<ApiResult<ListUpdatesResponse, ListUpdatesError>> ListUpdatesAsResult(ListUpdatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{name}/updates"),
            [new TemplateParam("name", request.Name)],
            [
                new Param("nodegroupName", request.NodegroupName),
                new Param("addonName", request.AddonName),
                new Param("capabilityName", request.CapabilityName),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListUpdatesResponse>(),
            ListUpdatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAddon2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an Amazon EKS add-on.
    /// </remarks>
    public Task<UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi> UpdateAddon2(UpdateAddon2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/addons/{addonName}/update"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi>(),
            UpdateAddon2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi"/> of <see cref="UpdateAddon2Error"/> instance.</returns>
    /// <remarks>
    /// Updates an Amazon EKS add-on.
    /// </remarks>
    public Task<ApiResult<UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi, UpdateAddon2Error>> UpdateAddon2AsResult(UpdateAddon2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/addons/{addonName}/update"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAddonResponseAmazonElasticKubernetesServiceUpdatesApi>(),
            UpdateAddon2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClusterVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateClusterVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an Amazon EKS cluster to the specified Kubernetes version. Your cluster continues to function during the update. The response output includes an update ID that you can use to track the status of your cluster update with the DescribeUpdate API operation. Cluster updates are asynchronous, and they should finish within a few minutes. During an update, the cluster status moves to UPDATING (this status transition is eventually consistent). When the update is complete (either Failed or Successful), the cluster status moves to Active. If your cluster has managed node groups attached to it, all of your node groups' Kubernetes versions must match the cluster's Kubernetes version in order to update the cluster to a new Kubernetes version.
    /// </remarks>
    public Task<UpdateClusterVersionResponse> UpdateClusterVersion(UpdateClusterVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{name}/updates"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterVersionResponse>(),
            UpdateClusterVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateClusterVersionResponse"/> of <see cref="UpdateClusterVersionError"/> instance.</returns>
    /// <remarks>
    /// Updates an Amazon EKS cluster to the specified Kubernetes version. Your cluster continues to function during the update. The response output includes an update ID that you can use to track the status of your cluster update with the DescribeUpdate API operation. Cluster updates are asynchronous, and they should finish within a few minutes. During an update, the cluster status moves to UPDATING (this status transition is eventually consistent). When the update is complete (either Failed or Successful), the cluster status moves to Active. If your cluster has managed node groups attached to it, all of your node groups' Kubernetes versions must match the cluster's Kubernetes version in order to update the cluster to a new Kubernetes version.
    /// </remarks>
    public Task<ApiResult<UpdateClusterVersionResponse, UpdateClusterVersionError>> UpdateClusterVersionAsResult(UpdateClusterVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{name}/updates"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterVersionResponse>(),
            UpdateClusterVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
