using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the MppVerifyReceiptMppVerifyReceiptPost operation.
/// </summary>
public sealed record MppVerifyReceiptMppVerifyReceiptPostRequest
{
    public Authorization? Authorization { get; init; }

    public required PayableReceiptVerifyRequest Body { get; init; }
}
