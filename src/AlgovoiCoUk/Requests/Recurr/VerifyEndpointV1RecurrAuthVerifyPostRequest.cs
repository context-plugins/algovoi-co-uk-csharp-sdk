using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Recurr;

/// <summary>
/// The inputs of the VerifyEndpointV1RecurrAuthVerifyPost operation.
/// </summary>
public sealed record VerifyEndpointV1RecurrAuthVerifyPostRequest
{
    public required VerifyRequest Body { get; init; }
}
