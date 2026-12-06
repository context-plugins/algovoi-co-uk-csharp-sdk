namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the DetectPaymentCheckoutTokenDetectGet operation.
/// </summary>
public sealed record DetectPaymentCheckoutTokenDetectGetRequest
{
    public required string Token { get; init; }
}
