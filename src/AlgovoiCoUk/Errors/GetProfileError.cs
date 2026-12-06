using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AlgovoiCoUk.Core.ErrorResponse;
using AlgovoiCoUk.Core.Models;
using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Errors;

public sealed class GetProfileError : ApiError
{
    private readonly Optional<ErrorGetProfile402> _errorGetProfile402Value;

    private readonly Optional<RawError> _noContentValue;

    private GetProfileError(Optional<ErrorGetProfile402> errorGetProfile402Value,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorGetProfile402Value = errorGetProfile402Value;
        _noContentValue = noContentValue;
    }

    private static GetProfileError AsErrorGetProfile402(ErrorGetProfile402 value) =>
        new(Optional<ErrorGetProfile402>.Some(value), default, default);

    private static GetProfileError AsNoContent(RawError value) => new(default, Optional<RawError>.Some(value), default);

    private static GetProfileError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorGetProfile402([NotNullWhen(true)] out ErrorGetProfile402? value) =>
        _errorGetProfile402Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorGetProfile402, TResult> onErrorGetProfile402,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorGetProfile402(out var errorGetProfile402Value) => onErrorGetProfile402(
                errorGetProfile402Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetProfileError)} holds no value.")
        };

    public void Match(Action<ErrorGetProfile402> onErrorGetProfile402,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetErrorGetProfile402(out var errorGetProfile402Value)) onErrorGetProfile402(errorGetProfile402Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetProfileError)} holds no value.");
    }

    private static Task<GetProfileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<ErrorGetProfile402>().As(AsErrorGetProfile402),
            404 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetProfileError> Response { get; } = new(Create);
}
