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
using AmazonEks.Requests.AddOns;

namespace AmazonEks.Api;

public sealed class AddOns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AddOns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAddonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon EKS add-on. Amazon EKS add-ons help to automate the provisioning and lifecycle management of common operational software for Amazon EKS clusters. For more information, see Amazon EKS add-ons in the Amazon EKS User Guide.
    /// </remarks>
    public Task<CreateAddonResponse> CreateAddon(CreateAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/addons"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAddonResponse>(),
            CreateAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAddonResponse"/> of <see cref="CreateAddonError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon EKS add-on. Amazon EKS add-ons help to automate the provisioning and lifecycle management of common operational software for Amazon EKS clusters. For more information, see Amazon EKS add-ons in the Amazon EKS User Guide.
    /// </remarks>
    public Task<ApiResult<CreateAddonResponse, CreateAddonError>> CreateAddonAsResult(CreateAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/addons"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAddonResponse>(),
            CreateAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAddonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon EKS add-on. When you remove an add-on, it's deleted from the cluster. You can always manually start an add-on on the cluster using the Kubernetes API.
    /// </remarks>
    public Task<DeleteAddonResponse> DeleteAddon(DeleteAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/addons/{addonName}"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [new Param("preserve", request.Preserve)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAddonResponse>(),
            DeleteAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteAddonResponse"/> of <see cref="DeleteAddonError"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon EKS add-on. When you remove an add-on, it's deleted from the cluster. You can always manually start an add-on on the cluster using the Kubernetes API.
    /// </remarks>
    public Task<ApiResult<DeleteAddonResponse, DeleteAddonError>> DeleteAddonAsResult(DeleteAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/addons/{addonName}"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [new Param("preserve", request.Preserve)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteAddonResponse>(),
            DeleteAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAddonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes an Amazon EKS add-on.
    /// </remarks>
    public Task<DescribeAddonResponse> DescribeAddon(DescribeAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/addons/{addonName}"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonResponse>(),
            DescribeAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAddonResponse"/> of <see cref="DescribeAddonError"/> instance.</returns>
    /// <remarks>
    /// Describes an Amazon EKS add-on.
    /// </remarks>
    public Task<ApiResult<DescribeAddonResponse, DescribeAddonError>> DescribeAddonAsResult(DescribeAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/addons/{addonName}"),
            [new TemplateParam("clusterName", request.ClusterName), new TemplateParam("addonName", request.AddonName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonResponse>(),
            DescribeAddonError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAddonConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAddonConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns configuration options.
    /// </remarks>
    public Task<DescribeAddonConfigurationResponse> DescribeAddonConfiguration(DescribeAddonConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/addons/configuration-schemas"),
            [],
            [new Param("addonName", request.AddonName), new Param("addonVersion", request.AddonVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonConfigurationResponse>(),
            DescribeAddonConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAddonConfigurationResponse"/> of <see cref="DescribeAddonConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Returns configuration options.
    /// </remarks>
    public Task<ApiResult<DescribeAddonConfigurationResponse, DescribeAddonConfigurationError>> DescribeAddonConfigurationAsResult(DescribeAddonConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/addons/configuration-schemas"),
            [],
            [new Param("addonName", request.AddonName), new Param("addonVersion", request.AddonVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonConfigurationResponse>(),
            DescribeAddonConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeAddonVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeAddonVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the versions for an add-on. Information such as the Kubernetes versions that you can use the add-on with, the owner, publisher, and the type of the add-on are returned.
    /// </remarks>
    public Task<DescribeAddonVersionsResponse> DescribeAddonVersions(DescribeAddonVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/addons/supported-versions"),
            [],
            [
                new Param("kubernetesVersion", request.KubernetesVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("addonName", request.AddonName),
                new Param("types", request.Types),
                new Param("publishers", request.Publishers),
                new Param("owners", request.Owners),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonVersionsResponse>(),
            DescribeAddonVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Addon Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeAddonVersionsResponse"/> of <see cref="DescribeAddonVersionsError"/> instance.</returns>
    /// <remarks>
    /// Describes the versions for an add-on. Information such as the Kubernetes versions that you can use the add-on with, the owner, publisher, and the type of the add-on are returned.
    /// </remarks>
    public Task<ApiResult<DescribeAddonVersionsResponse, DescribeAddonVersionsError>> DescribeAddonVersionsAsResult(DescribeAddonVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/addons/supported-versions"),
            [],
            [
                new Param("kubernetesVersion", request.KubernetesVersion),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("addonName", request.AddonName),
                new Param("types", request.Types),
                new Param("publishers", request.Publishers),
                new Param("owners", request.Owners),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeAddonVersionsResponse>(),
            DescribeAddonVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAddonsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the installed add-ons.
    /// </remarks>
    public Task<ListAddonsResponse> ListAddons(ListAddonsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/addons"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAddonsResponse>(),
            ListAddonsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAddonsResponse"/> of <see cref="ListAddonsError"/> instance.</returns>
    /// <remarks>
    /// Lists the installed add-ons.
    /// </remarks>
    public Task<ApiResult<ListAddonsResponse, ListAddonsError>> ListAddonsAsResult(ListAddonsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/addons"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAddonsResponse>(),
            ListAddonsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
