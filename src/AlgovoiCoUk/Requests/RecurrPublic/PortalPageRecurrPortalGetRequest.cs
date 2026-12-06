namespace AlgovoiCoUk.Requests.RecurrPublic;

/// <summary>
/// The inputs of the PortalPageRecurrPortalGet operation.
/// </summary>
public sealed record PortalPageRecurrPortalGetRequest
{
    /// <summary>
    /// Default chain for wallet-connect
    /// </summary>
    public string Chain { get; init; } = "base_mainnet";
}
