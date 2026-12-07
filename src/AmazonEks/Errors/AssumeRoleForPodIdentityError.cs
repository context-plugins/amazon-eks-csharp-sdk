using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class AssumeRoleForPodIdentityError : ApiError
{
    private readonly Optional<EksAuthAccessDeniedException> _eksAuthAccessDeniedExceptionValue;

    private readonly Optional<EksAuthResourceNotFoundException> _eksAuthResourceNotFoundExceptionValue;

    private readonly Optional<EksAuthServiceUnavailableException> _eksAuthServiceUnavailableExceptionValue;

    private readonly Optional<EksAuthThrottlingException> _eksAuthThrottlingExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private AssumeRoleForPodIdentityError(Optional<EksAuthAccessDeniedException> eksAuthAccessDeniedExceptionValue,
        Optional<EksAuthResourceNotFoundException> eksAuthResourceNotFoundExceptionValue,
        Optional<EksAuthServiceUnavailableException> eksAuthServiceUnavailableExceptionValue,
        Optional<EksAuthThrottlingException> eksAuthThrottlingExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _eksAuthAccessDeniedExceptionValue = eksAuthAccessDeniedExceptionValue;
        _eksAuthResourceNotFoundExceptionValue = eksAuthResourceNotFoundExceptionValue;
        _eksAuthServiceUnavailableExceptionValue = eksAuthServiceUnavailableExceptionValue;
        _eksAuthThrottlingExceptionValue = eksAuthThrottlingExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
    }

    private static AssumeRoleForPodIdentityError AsEksAuthAccessDeniedException(EksAuthAccessDeniedException value) =>
        new(Optional<EksAuthAccessDeniedException>.Some(value), default, default, default, default, default);

    private static AssumeRoleForPodIdentityError AsEksAuthResourceNotFoundException(EksAuthResourceNotFoundException value) =>
        new(default, Optional<EksAuthResourceNotFoundException>.Some(value), default, default, default, default);

    private static AssumeRoleForPodIdentityError AsEksAuthServiceUnavailableException(EksAuthServiceUnavailableException value) =>
        new(default, default, Optional<EksAuthServiceUnavailableException>.Some(value), default, default, default);

    private static AssumeRoleForPodIdentityError AsEksAuthThrottlingException(EksAuthThrottlingException value) =>
        new(default, default, default, Optional<EksAuthThrottlingException>.Some(value), default, default);

    private static AssumeRoleForPodIdentityError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, default, Optional<InternalServerException>.Some(value), default);

    private static AssumeRoleForPodIdentityError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetEksAuthAccessDeniedException([NotNullWhen(true)] out EksAuthAccessDeniedException? value) =>
        _eksAuthAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetEksAuthResourceNotFoundException([NotNullWhen(true)] out EksAuthResourceNotFoundException? value) =>
        _eksAuthResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetEksAuthServiceUnavailableException([NotNullWhen(true)] out EksAuthServiceUnavailableException? value) =>
        _eksAuthServiceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetEksAuthThrottlingException([NotNullWhen(true)] out EksAuthThrottlingException? value) =>
        _eksAuthThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<EksAuthAccessDeniedException, TResult> onEksAuthAccessDeniedException,
        Func<EksAuthResourceNotFoundException, TResult> onEksAuthResourceNotFoundException,
        Func<EksAuthServiceUnavailableException, TResult> onEksAuthServiceUnavailableException,
        Func<EksAuthThrottlingException, TResult> onEksAuthThrottlingException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEksAuthAccessDeniedException(
                out var eksAuthAccessDeniedExceptionValue) => onEksAuthAccessDeniedException(
                eksAuthAccessDeniedExceptionValue),
            _ when TryGetEksAuthResourceNotFoundException(
                out var eksAuthResourceNotFoundExceptionValue) => onEksAuthResourceNotFoundException(
                eksAuthResourceNotFoundExceptionValue),
            _ when TryGetEksAuthServiceUnavailableException(
                out var eksAuthServiceUnavailableExceptionValue) => onEksAuthServiceUnavailableException(
                eksAuthServiceUnavailableExceptionValue),
            _ when TryGetEksAuthThrottlingException(
                out var eksAuthThrottlingExceptionValue) => onEksAuthThrottlingException(
                eksAuthThrottlingExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AssumeRoleForPodIdentityError)} holds no value.")
        };

    public void Match(Action<EksAuthAccessDeniedException> onEksAuthAccessDeniedException,
        Action<EksAuthResourceNotFoundException> onEksAuthResourceNotFoundException,
        Action<EksAuthServiceUnavailableException> onEksAuthServiceUnavailableException,
        Action<EksAuthThrottlingException> onEksAuthThrottlingException,
        Action<InternalServerException> onInternalServerException,
        Action<RawError> otherwise)
    {
        if (TryGetEksAuthAccessDeniedException(
            out var eksAuthAccessDeniedExceptionValue)) onEksAuthAccessDeniedException(
            eksAuthAccessDeniedExceptionValue);
        else if (TryGetEksAuthResourceNotFoundException(
            out var eksAuthResourceNotFoundExceptionValue)) onEksAuthResourceNotFoundException(
            eksAuthResourceNotFoundExceptionValue);
        else if (TryGetEksAuthServiceUnavailableException(
            out var eksAuthServiceUnavailableExceptionValue)) onEksAuthServiceUnavailableException(
            eksAuthServiceUnavailableExceptionValue);
        else if (TryGetEksAuthThrottlingException(
            out var eksAuthThrottlingExceptionValue)) onEksAuthThrottlingException(eksAuthThrottlingExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AssumeRoleForPodIdentityError)} holds no value.");
    }

    private static Task<AssumeRoleForPodIdentityError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<EksAuthAccessDeniedException>().As(AsEksAuthAccessDeniedException),
            404 => response.Json<EksAuthResourceNotFoundException>().As(AsEksAuthResourceNotFoundException),
            429 => response.Json<EksAuthThrottlingException>().As(AsEksAuthThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            503 => response.Json<EksAuthServiceUnavailableException>().As(AsEksAuthServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssumeRoleForPodIdentityError> Response { get; } = new(Create);
}
