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
using AmazonEks.Requests.NodeGroups;

namespace AmazonEks.Api;

public sealed class NodeGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NodeGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateNodegroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateNodegroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a managed node group for an Amazon EKS cluster. You can only create a node group for your cluster that is equal to the current Kubernetes version for the cluster. All node groups are created with the latest AMI release version for the respective minor Kubernetes version of the cluster, unless you deploy a custom AMI using a launch template. For later updates, you will only be able to update a node group using a launch template only if it was originally deployed with a launch template. Additionally, the launch template ID or name must match what was used when the node group was created. You can update the launch template version with necessary changes. For more information about using launch templates, see Customizing managed nodes with launch templates. An Amazon EKS managed node group is an Amazon EC2 Auto Scaling group and associated Amazon EC2 instances that are managed by Amazon Web Services for an Amazon EKS cluster. For more information, see Managed node groups in the Amazon EKS User Guide. Windows AMI types are only supported for commercial Amazon Web Services Regions that support Windows on Amazon EKS.
    /// </remarks>
    public Task<CreateNodegroupResponse> CreateNodegroup(CreateNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/node-groups"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNodegroupResponse>(),
            CreateNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateNodegroupResponse"/> of <see cref="CreateNodegroupError"/> instance.</returns>
    /// <remarks>
    /// Creates a managed node group for an Amazon EKS cluster. You can only create a node group for your cluster that is equal to the current Kubernetes version for the cluster. All node groups are created with the latest AMI release version for the respective minor Kubernetes version of the cluster, unless you deploy a custom AMI using a launch template. For later updates, you will only be able to update a node group using a launch template only if it was originally deployed with a launch template. Additionally, the launch template ID or name must match what was used when the node group was created. You can update the launch template version with necessary changes. For more information about using launch templates, see Customizing managed nodes with launch templates. An Amazon EKS managed node group is an Amazon EC2 Auto Scaling group and associated Amazon EC2 instances that are managed by Amazon Web Services for an Amazon EKS cluster. For more information, see Managed node groups in the Amazon EKS User Guide. Windows AMI types are only supported for commercial Amazon Web Services Regions that support Windows on Amazon EKS.
    /// </remarks>
    public Task<ApiResult<CreateNodegroupResponse, CreateNodegroupError>> CreateNodegroupAsResult(CreateNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/node-groups"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateNodegroupResponse>(),
            CreateNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteNodegroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteNodegroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a managed node group.
    /// </remarks>
    public Task<DeleteNodegroupResponse> DeleteNodegroup(DeleteNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/node-groups/{nodegroupName}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("nodegroupName", request.NodegroupName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteNodegroupResponse>(),
            DeleteNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteNodegroupResponse"/> of <see cref="DeleteNodegroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes a managed node group.
    /// </remarks>
    public Task<ApiResult<DeleteNodegroupResponse, DeleteNodegroupError>> DeleteNodegroupAsResult(DeleteNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/node-groups/{nodegroupName}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("nodegroupName", request.NodegroupName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteNodegroupResponse>(),
            DeleteNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeNodegroupResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeNodegroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes a managed node group.
    /// </remarks>
    public Task<DescribeNodegroupResponse> DescribeNodegroup(DescribeNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/node-groups/{nodegroupName}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("nodegroupName", request.NodegroupName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeNodegroupResponse>(),
            DescribeNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Nodegroup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeNodegroupResponse"/> of <see cref="DescribeNodegroupError"/> instance.</returns>
    /// <remarks>
    /// Describes a managed node group.
    /// </remarks>
    public Task<ApiResult<DescribeNodegroupResponse, DescribeNodegroupError>> DescribeNodegroupAsResult(DescribeNodegroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/node-groups/{nodegroupName}"),
            [
                new TemplateParam("clusterName", request.ClusterName),
                new TemplateParam("nodegroupName", request.NodegroupName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeNodegroupResponse>(),
            DescribeNodegroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Nodegroups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNodegroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNodegroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the managed node groups associated with the specified cluster in your Amazon Web Services account in the specified Amazon Web Services Region. Self-managed node groups aren't listed.
    /// </remarks>
    public Task<ListNodegroupsResponse> ListNodegroups(ListNodegroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/clusters/{clusterName}/node-groups"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNodegroupsResponse>(),
            ListNodegroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Nodegroups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNodegroupsResponse"/> of <see cref="ListNodegroupsError"/> instance.</returns>
    /// <remarks>
    /// Lists the managed node groups associated with the specified cluster in your Amazon Web Services account in the specified Amazon Web Services Region. Self-managed node groups aren't listed.
    /// </remarks>
    public Task<ApiResult<ListNodegroupsResponse, ListNodegroupsError>> ListNodegroupsAsResult(ListNodegroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/clusters/{clusterName}/node-groups"),
            [new TemplateParam("clusterName", request.ClusterName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNodegroupsResponse>(),
            ListNodegroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
