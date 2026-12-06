namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainBridgeInfoCheckoutTokenXchainBridgeInfoGet operation.
/// </summary>
public sealed record XchainBridgeInfoCheckoutTokenXchainBridgeInfoGetRequest
{
    public required string Token { get; init; }
}
