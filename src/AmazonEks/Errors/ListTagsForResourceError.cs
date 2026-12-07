using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonEks.Core.ErrorResponse;
using AmazonEks.Core.Models;
using AmazonEks.Models;

namespace AmazonEks.Errors;

public sealed class ListTagsForResourceError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<NotFoundException> _notFoundExceptionValue;

    private ListTagsForResourceError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<NotFoundException> notFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _notFoundExceptionValue = notFoundExceptionValue;
    }

    private static ListTagsForResourceError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default);

    private static ListTagsForResourceError AsNotFoundException(NotFoundException value) =>
        new(default, Optional<NotFoundException>.Some(value), default);

    private static ListTagsForResourceError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value) =>
        _notFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<NotFoundException, TResult> onNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetNotFoundException(out var notFoundExceptionValue) => onNotFoundException(
                notFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListTagsForResourceError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<NotFoundException> onNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetNotFoundException(out var notFoundExceptionValue)) onNotFoundException(notFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListTagsForResourceError)} holds no value.");
    }

    private static Task<ListTagsForResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            404 => response.Json<NotFoundException>().As(AsNotFoundException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListTagsForResourceError> Response { get; } = new(Create);
}
