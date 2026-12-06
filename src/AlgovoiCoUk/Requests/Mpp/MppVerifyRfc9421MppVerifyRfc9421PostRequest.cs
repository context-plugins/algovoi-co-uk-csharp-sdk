using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the MppVerifyRfc9421MppVerifyRfc9421Post operation.
/// </summary>
public sealed record MppVerifyRfc9421MppVerifyRfc9421PostRequest
{
    public Authorization? Authorization { get; init; }

    public required PayableRfc9421VerifyRequest Body { get; init; }
}
