using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Recurr;

/// <summary>
/// The inputs of the ChallengeEndpointV1RecurrAuthChallengePost operation.
/// </summary>
public sealed record ChallengeEndpointV1RecurrAuthChallengePostRequest
{
    public required ChallengeRequest Body { get; init; }
}
