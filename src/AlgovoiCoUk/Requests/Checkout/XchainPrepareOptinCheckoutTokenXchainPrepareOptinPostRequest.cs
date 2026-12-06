namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainPrepareOptinCheckoutTokenXchainPrepareOptinPost operation.
/// </summary>
public sealed record XchainPrepareOptinCheckoutTokenXchainPrepareOptinPostRequest
{
    public required string Token { get; init; }
}
