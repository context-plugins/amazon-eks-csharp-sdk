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
using AmazonEks.Requests.EksAnywhereSubscriptions;

namespace AmazonEks.Api;

public sealed class EksAnywhereSubscriptions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EksAnywhereSubscriptions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEksAnywhereSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEksAnywhereSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an EKS Anywhere subscription. When a subscription is created, it is a contract agreement for the length of the term specified in the request. Licenses that are used to validate support are provisioned in Amazon Web Services License Manager and the caller account is granted access to EKS Anywhere Curated Packages.
    /// </remarks>
    public Task<CreateEksAnywhereSubscriptionResponse> CreateEksAnywhereSubscription(CreateEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/eks-anywhere-subscriptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEksAnywhereSubscriptionResponse>(),
            CreateEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEksAnywhereSubscriptionResponse"/> of <see cref="CreateEksAnywhereSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Creates an EKS Anywhere subscription. When a subscription is created, it is a contract agreement for the length of the term specified in the request. Licenses that are used to validate support are provisioned in Amazon Web Services License Manager and the caller account is granted access to EKS Anywhere Curated Packages.
    /// </remarks>
    public Task<ApiResult<CreateEksAnywhereSubscriptionResponse, CreateEksAnywhereSubscriptionError>> CreateEksAnywhereSubscriptionAsResult(CreateEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/eks-anywhere-subscriptions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEksAnywhereSubscriptionResponse>(),
            CreateEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteEksAnywhereSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEksAnywhereSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an expired or inactive subscription. Deleting inactive subscriptions removes them from the Amazon Web Services Management Console view and from list/describe API responses. Subscriptions can only be cancelled within 7 days of creation and are cancelled by creating a ticket in the Amazon Web Services Support Center.
    /// </remarks>
    public Task<DeleteEksAnywhereSubscriptionResponse> DeleteEksAnywhereSubscription(DeleteEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEksAnywhereSubscriptionResponse>(),
            DeleteEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteEksAnywhereSubscriptionResponse"/> of <see cref="DeleteEksAnywhereSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Deletes an expired or inactive subscription. Deleting inactive subscriptions removes them from the Amazon Web Services Management Console view and from list/describe API responses. Subscriptions can only be cancelled within 7 days of creation and are cancelled by creating a ticket in the Amazon Web Services Support Center.
    /// </remarks>
    public Task<ApiResult<DeleteEksAnywhereSubscriptionResponse, DeleteEksAnywhereSubscriptionError>> DeleteEksAnywhereSubscriptionAsResult(DeleteEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteEksAnywhereSubscriptionResponse>(),
            DeleteEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeEksAnywhereSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeEksAnywhereSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns descriptive information about a subscription.
    /// </remarks>
    public Task<DescribeEksAnywhereSubscriptionResponse> DescribeEksAnywhereSubscription(DescribeEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEksAnywhereSubscriptionResponse>(),
            DescribeEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeEksAnywhereSubscriptionResponse"/> of <see cref="DescribeEksAnywhereSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Returns descriptive information about a subscription.
    /// </remarks>
    public Task<ApiResult<DescribeEksAnywhereSubscriptionResponse, DescribeEksAnywhereSubscriptionError>> DescribeEksAnywhereSubscriptionAsResult(DescribeEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeEksAnywhereSubscriptionResponse>(),
            DescribeEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Eks Anywhere Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEksAnywhereSubscriptionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEksAnywhereSubscriptionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays the full description of the subscription.
    /// </remarks>
    public Task<ListEksAnywhereSubscriptionsResponse> ListEksAnywhereSubscriptions(ListEksAnywhereSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/eks-anywhere-subscriptions"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("includeStatus", request.IncludeStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEksAnywhereSubscriptionsResponse>(),
            ListEksAnywhereSubscriptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Eks Anywhere Subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEksAnywhereSubscriptionsResponse"/> of <see cref="ListEksAnywhereSubscriptionsError"/> instance.</returns>
    /// <remarks>
    /// Displays the full description of the subscription.
    /// </remarks>
    public Task<ApiResult<ListEksAnywhereSubscriptionsResponse, ListEksAnywhereSubscriptionsError>> ListEksAnywhereSubscriptionsAsResult(ListEksAnywhereSubscriptionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/eks-anywhere-subscriptions"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("includeStatus", request.IncludeStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEksAnywhereSubscriptionsResponse>(),
            ListEksAnywhereSubscriptionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEksAnywhereSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEksAnywhereSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an EKS Anywhere Subscription. Only auto renewal and tags can be updated after subscription creation.
    /// </remarks>
    public Task<UpdateEksAnywhereSubscriptionResponse> UpdateEksAnywhereSubscription(UpdateEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEksAnywhereSubscriptionResponse>(),
            UpdateEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Eks Anywhere Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEksAnywhereSubscriptionResponse"/> of <see cref="UpdateEksAnywhereSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Update an EKS Anywhere Subscription. Only auto renewal and tags can be updated after subscription creation.
    /// </remarks>
    public Task<ApiResult<UpdateEksAnywhereSubscriptionResponse, UpdateEksAnywhereSubscriptionError>> UpdateEksAnywhereSubscriptionAsResult(UpdateEksAnywhereSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/eks-anywhere-subscriptions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEksAnywhereSubscriptionResponse>(),
            UpdateEksAnywhereSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
