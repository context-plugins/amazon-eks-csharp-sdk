using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class DisassociateIdentityProviderConfigError : ApiError
{
    private readonly Optional<ClientException> _clientExceptionValue;

    private readonly Optional<ResourceInUseException> _resourceInUseExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private DisassociateIdentityProviderConfigError(Optional<ClientException> clientExceptionValue,
        Optional<ResourceInUseException> resourceInUseExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _clientExceptionValue = clientExceptionValue;
        _resourceInUseExceptionValue = resourceInUseExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serverExceptionValue = serverExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static DisassociateIdentityProviderConfigError AsClientException(ClientException value) =>
        new(Optional<ClientException>.Some(value), default, default, default, default, default);

    private static DisassociateIdentityProviderConfigError AsResourceInUseException(ResourceInUseException value) =>
        new(default, Optional<ResourceInUseException>.Some(value), default, default, default, default);

    private static DisassociateIdentityProviderConfigError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static DisassociateIdentityProviderConfigError AsServerException(ServerException value) =>
        new(default, default, default, Optional<ServerException>.Some(value), default, default);

    private static DisassociateIdentityProviderConfigError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static DisassociateIdentityProviderConfigError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetClientException([NotNullWhen(true)] out ClientException? value) =>
        _clientExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value) =>
        _resourceInUseExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ClientException, TResult> onClientException,
        Func<ResourceInUseException, TResult> onResourceInUseException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServerException, TResult> onServerException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetClientException(out var clientExceptionValue) => onClientException(clientExceptionValue),
            _ when TryGetResourceInUseException(out var resourceInUseExceptionValue) => onResourceInUseException(
                resourceInUseExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DisassociateIdentityProviderConfigError)} holds no value.")
        };

    public void Match(Action<ClientException> onClientException,
        Action<ResourceInUseException> onResourceInUseException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServerException> onServerException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetClientException(out var clientExceptionValue)) onClientException(clientExceptionValue);
        else if (TryGetResourceInUseException(out var resourceInUseExceptionValue)) onResourceInUseException(
            resourceInUseExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DisassociateIdentityProviderConfigError)} holds no value.");
    }

    private static Task<DisassociateIdentityProviderConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ClientException>().As(AsClientException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceInUseException>().As(AsResourceInUseException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<ServerException>().As(AsServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DisassociateIdentityProviderConfigError> Response { get; } = new(Create);
}
