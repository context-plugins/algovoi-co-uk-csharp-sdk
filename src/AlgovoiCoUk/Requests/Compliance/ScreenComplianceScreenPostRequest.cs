using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Compliance;

/// <summary>
/// The inputs of the ScreenComplianceScreenPost operation.
/// </summary>
public sealed record ScreenComplianceScreenPostRequest
{
    public required ScreenRequest Body { get; init; }
}
