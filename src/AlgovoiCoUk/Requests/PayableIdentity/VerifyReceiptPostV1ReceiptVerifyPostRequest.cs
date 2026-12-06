using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.PayableIdentity;

/// <summary>
/// The inputs of the VerifyReceiptPostV1ReceiptVerifyPost operation.
/// </summary>
public sealed record VerifyReceiptPostV1ReceiptVerifyPostRequest
{
    public required ReceiptVerifyRequest Body { get; init; }
}
