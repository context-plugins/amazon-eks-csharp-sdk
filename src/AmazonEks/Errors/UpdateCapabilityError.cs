using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class UpdateCapabilityError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ResourceInUseException> _resourceInUseExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private UpdateCapabilityError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ResourceInUseException> resourceInUseExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _resourceInUseExceptionValue = resourceInUseExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serverExceptionValue = serverExceptionValue;
    }

    private static UpdateCapabilityError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static UpdateCapabilityError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, Optional<InvalidParameterException>.Some(value), default, default, default, default);

    private static UpdateCapabilityError AsResourceInUseException(ResourceInUseException value) =>
        new(default, default, Optional<ResourceInUseException>.Some(value), default, default, default);

    private static UpdateCapabilityError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static UpdateCapabilityError AsServerException(ServerException value) =>
        new(default, default, default, default, Optional<ServerException>.Some(value), default);

    private static UpdateCapabilityError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value) =>
        _resourceInUseExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ResourceInUseException, TResult> onResourceInUseException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServerException, TResult> onServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetResourceInUseException(out var resourceInUseExceptionValue) => onResourceInUseException(
                resourceInUseExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateCapabilityError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ResourceInUseException> onResourceInUseException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServerException> onServerException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetResourceInUseException(out var resourceInUseExceptionValue)) onResourceInUseException(
            resourceInUseExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateCapabilityError)} holds no value.");
    }

    private static Task<UpdateCapabilityError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ResourceInUseException>().As(AsResourceInUseException),
            500 => response.Json<ServerException>().As(AsServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateCapabilityError> Response { get; } = new(Create);
}
