namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the CheckoutSubmitTxnCheckoutTokenSubmitTxnPost operation.
/// </summary>
public sealed record CheckoutSubmitTxnCheckoutTokenSubmitTxnPostRequest
{
    public required string Token { get; init; }
}
