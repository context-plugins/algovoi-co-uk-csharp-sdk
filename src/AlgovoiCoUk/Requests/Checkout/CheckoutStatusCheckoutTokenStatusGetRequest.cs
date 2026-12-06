namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the CheckoutStatusCheckoutTokenStatusGet operation.
/// </summary>
public sealed record CheckoutStatusCheckoutTokenStatusGetRequest
{
    public required string Token { get; init; }
}
