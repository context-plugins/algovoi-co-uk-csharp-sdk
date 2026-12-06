namespace AlgovoiCoUk.Requests.RecurringHostedAuth;

/// <summary>
/// The inputs of the ResolveTokenV1RecurringAuthTokenGet operation.
/// </summary>
public sealed record ResolveTokenV1RecurringAuthTokenGetRequest
{
    public required string Token { get; init; }
}
