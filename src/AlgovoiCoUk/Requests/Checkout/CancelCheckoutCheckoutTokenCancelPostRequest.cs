using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the CancelCheckoutCheckoutTokenCancelPost operation.
/// </summary>
public sealed record CancelCheckoutCheckoutTokenCancelPostRequest
{
    public required string Token { get; init; }

    public required CancelCheckoutRequest Body { get; init; }
}
