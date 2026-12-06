namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainSubmitCheckoutTokenXchainSubmitPost operation.
/// </summary>
public sealed record XchainSubmitCheckoutTokenXchainSubmitPostRequest
{
    public required string Token { get; init; }
}
