namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the AbandonCheckoutCheckoutTokenAbandonPost operation.
/// </summary>
public sealed record AbandonCheckoutCheckoutTokenAbandonPostRequest
{
    public required string Token { get; init; }
}
