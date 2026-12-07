using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class DeregisterClusterError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ClientException> _clientExceptionValue;

    private readonly Optional<ResourceInUseException> _resourceInUseExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private DeregisterClusterError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ClientException> clientExceptionValue,
        Optional<ResourceInUseException> resourceInUseExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _clientExceptionValue = clientExceptionValue;
        _resourceInUseExceptionValue = resourceInUseExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serverExceptionValue = serverExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static DeregisterClusterError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static DeregisterClusterError AsClientException(ClientException value) =>
        new(default, Optional<ClientException>.Some(value), default, default, default, default, default);

    private static DeregisterClusterError AsResourceInUseException(ResourceInUseException value) =>
        new(default, default, Optional<ResourceInUseException>.Some(value), default, default, default, default);

    private static DeregisterClusterError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static DeregisterClusterError AsServerException(ServerException value) =>
        new(default, default, default, default, Optional<ServerException>.Some(value), default, default);

    private static DeregisterClusterError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, default, default, Optional<ServiceUnavailableException>.Some(value), default);

    private static DeregisterClusterError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetClientException([NotNullWhen(true)] out ClientException? value) =>
        _clientExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value) =>
        _resourceInUseExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ClientException, TResult> onClientException,
        Func<ResourceInUseException, TResult> onResourceInUseException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServerException, TResult> onServerException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetClientException(out var clientExceptionValue) => onClientException(clientExceptionValue),
            _ when TryGetResourceInUseException(out var resourceInUseExceptionValue) => onResourceInUseException(
                resourceInUseExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeregisterClusterError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ClientException> onClientException,
        Action<ResourceInUseException> onResourceInUseException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServerException> onServerException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetClientException(out var clientExceptionValue)) onClientException(clientExceptionValue);
        else if (TryGetResourceInUseException(out var resourceInUseExceptionValue)) onResourceInUseException(
            resourceInUseExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeregisterClusterError)} holds no value.");
    }

    private static Task<DeregisterClusterError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ClientException>().As(AsClientException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceInUseException>().As(AsResourceInUseException),
            500 => response.Json<ServerException>().As(AsServerException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeregisterClusterError> Response { get; } = new(Create);
}
