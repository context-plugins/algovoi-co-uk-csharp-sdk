using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Payable;

/// <summary>
/// The inputs of the PayVerifyReceiptPayV1VerifyReceiptPost operation.
/// </summary>
public sealed record PayVerifyReceiptPayV1VerifyReceiptPostRequest
{
    public XPaymentModel? XPayment { get; init; }

    public required PayableReceiptVerifyRequest Body { get; init; }
}
