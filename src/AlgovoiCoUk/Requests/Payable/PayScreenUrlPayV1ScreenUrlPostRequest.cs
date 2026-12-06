using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Payable;

/// <summary>
/// The inputs of the PayScreenUrlPayV1ScreenUrlPost operation.
/// </summary>
public sealed record PayScreenUrlPayV1ScreenUrlPostRequest
{
    public XPaymentModel? XPayment { get; init; }

    public required PayableUrlScreenRequest Body { get; init; }
}
