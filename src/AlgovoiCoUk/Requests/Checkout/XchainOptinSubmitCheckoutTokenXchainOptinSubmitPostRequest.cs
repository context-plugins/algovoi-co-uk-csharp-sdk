namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainOptinSubmitCheckoutTokenXchainOptinSubmitPost operation.
/// </summary>
public sealed record XchainOptinSubmitCheckoutTokenXchainOptinSubmitPostRequest
{
    public required string Token { get; init; }
}
