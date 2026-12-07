using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class ListCapabilitiesError : ApiError
{
    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private ListCapabilitiesError(Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _serverExceptionValue = serverExceptionValue;
    }

    private static ListCapabilitiesError AsInvalidParameterException(InvalidParameterException value) =>
        new(Optional<InvalidParameterException>.Some(value), default, default);

    private static ListCapabilitiesError AsServerException(ServerException value) =>
        new(default, Optional<ServerException>.Some(value), default);

    private static ListCapabilitiesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ServerException, TResult> onServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListCapabilitiesError)} holds no value.")
        };

    public void Match(Action<InvalidParameterException> onInvalidParameterException,
        Action<ServerException> onServerException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListCapabilitiesError)} holds no value.");
    }

    private static Task<ListCapabilitiesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            500 => response.Json<ServerException>().As(AsServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListCapabilitiesError> Response { get; } = new(Create);
}
