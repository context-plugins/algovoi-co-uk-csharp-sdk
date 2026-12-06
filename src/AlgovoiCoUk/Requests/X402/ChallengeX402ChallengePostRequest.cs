using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.X402;

/// <summary>
/// The inputs of the ChallengeX402ChallengePost operation.
/// </summary>
public sealed record ChallengeX402ChallengePostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required ChallengeRequestAlgoVoiGatewayX402Api Body { get; init; }
}
