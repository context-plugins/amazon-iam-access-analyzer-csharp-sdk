using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonIamAccessAnalyzer.Core.ErrorResponse;
using AmazonIamAccessAnalyzer.Core.Models;
using AmazonIamAccessAnalyzer.Models;

namespace AmazonIamAccessAnalyzer.Errors;

public sealed class CheckAccessNotGrantedError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<InvalidParameterException> _invalidParameterExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<UnprocessableEntityException> _unprocessableEntityExceptionValue;

    private CheckAccessNotGrantedError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<InvalidParameterException> invalidParameterExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<UnprocessableEntityException> unprocessableEntityExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _invalidParameterExceptionValue = invalidParameterExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _unprocessableEntityExceptionValue = unprocessableEntityExceptionValue;
    }

    private static CheckAccessNotGrantedError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static CheckAccessNotGrantedError AsInternalServerException(InternalServerException value) =>
        new(default, Optional<InternalServerException>.Some(value), default, default, default, default);

    private static CheckAccessNotGrantedError AsInvalidParameterException(InvalidParameterException value) =>
        new(default, default, Optional<InvalidParameterException>.Some(value), default, default, default);

    private static CheckAccessNotGrantedError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static CheckAccessNotGrantedError AsUnprocessableEntityException(UnprocessableEntityException value) =>
        new(default, default, default, default, Optional<UnprocessableEntityException>.Some(value), default);

    private static CheckAccessNotGrantedError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidParameterException([NotNullWhen(true)] out InvalidParameterException? value) =>
        _invalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetUnprocessableEntityException([NotNullWhen(true)] out UnprocessableEntityException? value) =>
        _unprocessableEntityExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<InvalidParameterException, TResult> onInvalidParameterException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<UnprocessableEntityException, TResult> onUnprocessableEntityException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetInvalidParameterException(
                out var invalidParameterExceptionValue) => onInvalidParameterException(invalidParameterExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetUnprocessableEntityException(
                out var unprocessableEntityExceptionValue) => onUnprocessableEntityException(
                unprocessableEntityExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CheckAccessNotGrantedError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<InvalidParameterException> onInvalidParameterException,
        Action<ThrottlingException> onThrottlingException,
        Action<UnprocessableEntityException> onUnprocessableEntityException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetInvalidParameterException(out var invalidParameterExceptionValue)) onInvalidParameterException(
            invalidParameterExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetUnprocessableEntityException(
            out var unprocessableEntityExceptionValue)) onUnprocessableEntityException(
            unprocessableEntityExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CheckAccessNotGrantedError)} holds no value.");
    }

    private static Task<CheckAccessNotGrantedError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidParameterException>().As(AsInvalidParameterException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            422 => response.Json<UnprocessableEntityException>().As(AsUnprocessableEntityException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CheckAccessNotGrantedError> Response { get; } = new(Create);
}
