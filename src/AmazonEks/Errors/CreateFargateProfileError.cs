using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class CreateFargateProfileError : ApiError
{
    private readonly Optional<ClientException> _clientExceptionValue;

    private readonly Optional<ServerException> _serverExceptionValue;

    private CreateFargateProfileError(Optional<ClientException> clientExceptionValue,
        Optional<ServerException> serverExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _clientExceptionValue = clientExceptionValue;
        _serverExceptionValue = serverExceptionValue;
    }

    private static CreateFargateProfileError AsClientException(ClientException value) =>
        new(Optional<ClientException>.Some(value), default, default);

    private static CreateFargateProfileError AsServerException(ServerException value) =>
        new(default, Optional<ServerException>.Some(value), default);

    private static CreateFargateProfileError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetClientException([NotNullWhen(true)] out ClientException? value) =>
        _clientExceptionValue.TryGetValue(out value);

    public bool TryGetServerException([NotNullWhen(true)] out ServerException? value) =>
        _serverExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ClientException, TResult> onClientException,
        Func<ServerException, TResult> onServerException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetClientException(out var clientExceptionValue) => onClientException(clientExceptionValue),
            _ when TryGetServerException(out var serverExceptionValue) => onServerException(serverExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateFargateProfileError)} holds no value.")
        };

    public void Match(Action<ClientException> onClientException,
        Action<ServerException> onServerException,
        Action<RawError> otherwise)
    {
        if (TryGetClientException(out var clientExceptionValue)) onClientException(clientExceptionValue);
        else if (TryGetServerException(out var serverExceptionValue)) onServerException(serverExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateFargateProfileError)} holds no value.");
    }

    private static Task<CreateFargateProfileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ClientException>().As(AsClientException),
            500 => response.Json<ServerException>().As(AsServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateFargateProfileError> Response { get; } = new(Create);
}
