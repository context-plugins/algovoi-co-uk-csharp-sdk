using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.Compliance;

/// <summary>
/// The inputs of the VerifyReceiptV1ReceiptVerifyPost operation.
/// </summary>
public sealed record VerifyReceiptV1ReceiptVerifyPostRequest
{
    public required ReceiptVerifyRequest Body { get; init; }
}
