namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the CheckoutBuildTxnCheckoutTokenBuildTxnGet operation.
/// </summary>
public sealed record CheckoutBuildTxnCheckoutTokenBuildTxnGetRequest
{
    public required string Token { get; init; }

    public required string Sender { get; init; }
}
