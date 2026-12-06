using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Compliance;

/// <summary>
/// The inputs of the TrustQueryComplianceTrustQueryPost operation.
/// </summary>
public sealed record TrustQueryComplianceTrustQueryPostRequest
{
    public required TrustQueryRequest Body { get; init; }
}
