namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainBridgeSendCheckoutTokenXchainBridgeSendPost operation.
/// </summary>
public sealed record XchainBridgeSendCheckoutTokenXchainBridgeSendPostRequest
{
    public required string Token { get; init; }
}
