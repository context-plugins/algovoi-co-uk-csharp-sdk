using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Verify;

/// <summary>
/// The inputs of the VerifyActionRefVerifyActionRefPost operation.
/// </summary>
public sealed record VerifyActionRefVerifyActionRefPostRequest
{
    public required ActionRefRequest Body { get; init; }
}
