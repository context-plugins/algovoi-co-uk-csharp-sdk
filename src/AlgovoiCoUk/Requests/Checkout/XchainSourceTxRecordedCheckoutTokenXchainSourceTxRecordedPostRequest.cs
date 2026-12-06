namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPost operation.
/// </summary>
public sealed record XchainSourceTxRecordedCheckoutTokenXchainSourceTxRecordedPostRequest
{
    public required string Token { get; init; }
}
