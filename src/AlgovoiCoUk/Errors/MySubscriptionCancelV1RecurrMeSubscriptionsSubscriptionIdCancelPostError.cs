using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Errors;

public sealed class MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default);

    private static MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError, Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError)} holds no value.");
    }

    private static Task<MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostError> Response { get; } = new(
        Create);
}
