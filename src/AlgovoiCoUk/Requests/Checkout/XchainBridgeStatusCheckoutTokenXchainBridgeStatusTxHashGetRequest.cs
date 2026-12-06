namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGet operation.
/// </summary>
public sealed record XchainBridgeStatusCheckoutTokenXchainBridgeStatusTxHashGetRequest
{
    public required string Token { get; init; }

    public required string TxHash { get; init; }
}
