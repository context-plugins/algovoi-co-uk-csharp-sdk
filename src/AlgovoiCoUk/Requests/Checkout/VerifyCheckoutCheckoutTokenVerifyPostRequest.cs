using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the VerifyCheckoutCheckoutTokenVerifyPost operation.
/// </summary>
public sealed record VerifyCheckoutCheckoutTokenVerifyPostRequest
{
    public required string Token { get; init; }

    public required CheckoutVerifyRequest Body { get; init; }
}
