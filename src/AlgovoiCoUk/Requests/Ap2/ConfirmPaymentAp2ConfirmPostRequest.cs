using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the ConfirmPaymentAp2ConfirmPost operation.
/// </summary>
public sealed record ConfirmPaymentAp2ConfirmPostRequest
{
    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required Ap2ConfirmRequest Body { get; init; }
}
