namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the CheckoutQrCheckoutTokenQrGet operation.
/// </summary>
public sealed record CheckoutQrCheckoutTokenQrGetRequest
{
    public required string Token { get; init; }

    public required string Data { get; init; }
}
