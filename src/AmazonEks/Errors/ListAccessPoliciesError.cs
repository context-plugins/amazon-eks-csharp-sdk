using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class ListAccessPoliciesError : ApiError
{
    private readonly Optional<ServerException> _serverExceptionValue;

    private ListAccessPoliciesError(Optional<ServerException> serverExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _serverExceptionValue = serverExceptionValue;
    }

    private static ListAccessPoliciesError AsServerException(ServerException value) =>
        new(Optional<ServerException>.Some(value), default);

    private static ListAccessPoliciesError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ServerException, TResult> onServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListAccessPoliciesError)} holds no value.")
        };

    public void Match(Action<ServerException> onServerException, Action<RawError> otherwise)
    {
        if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListAccessPoliciesError)} holds no value.");
    }

    private static Task<ListAccessPoliciesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<ServerException>().As(AsServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListAccessPoliciesError> Response { get; } = new(Create);
}
