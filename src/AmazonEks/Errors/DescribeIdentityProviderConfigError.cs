using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class DescribeIdentityProviderConfigError : ApiError
{
    private readonly Optional<ClientException> _clientExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private DescribeIdentityProviderConfigError(Optional<ClientException> clientExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _clientExceptionValue = clientExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serverExceptionValue = serverExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static DescribeIdentityProviderConfigError AsClientException(ClientException value) =>
        new(Optional<ClientException>.Some(value), default, default, default, default);

    private static DescribeIdentityProviderConfigError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static DescribeIdentityProviderConfigError AsServerException(ServerException value) =>
        new(default, default, Optional<ServerException>.Some(value), default, default);

    private static DescribeIdentityProviderConfigError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, Optional<ServiceUnavailableException>.Some(value), default);

    private static DescribeIdentityProviderConfigError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetClientException([NotNullWhen(true)] out ClientException? value) =>
        _clientExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ClientException, TResult> onClientException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServerException, TResult> onServerException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetClientException(out var clientExceptionValue) => onClientException(clientExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeIdentityProviderConfigError)} holds no value.")
        };

    public void Match(Action<ClientException> onClientException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServerException> onServerException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetClientException(out var clientExceptionValue)) onClientException(clientExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeIdentityProviderConfigError)} holds no value.");
    }

    private static Task<DescribeIdentityProviderConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ClientException>().As(AsClientException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            500 => response.Json<ServerException>().As(AsServerException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeIdentityProviderConfigError> Response { get; } = new(Create);
}
