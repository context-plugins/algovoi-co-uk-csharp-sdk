namespace AlgovoiCoUk.Requests.Checkout;

/// <summary>
/// The inputs of the XchainPrepareCheckoutTokenXchainPreparePost operation.
/// </summary>
public sealed record XchainPrepareCheckoutTokenXchainPreparePostRequest
{
    public required string Token { get; init; }
}
