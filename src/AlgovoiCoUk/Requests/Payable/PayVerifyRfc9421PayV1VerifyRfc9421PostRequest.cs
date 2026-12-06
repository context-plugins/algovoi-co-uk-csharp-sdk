using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Payable;

/// <summary>
/// The inputs of the PayVerifyRfc9421PayV1VerifyRfc9421Post operation.
/// </summary>
public sealed record PayVerifyRfc9421PayV1VerifyRfc9421PostRequest
{
    public XPaymentModel? XPayment { get; init; }

    public required PayableRfc9421VerifyRequest Body { get; init; }
}
