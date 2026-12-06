using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the InitiatePaymentAp2PayPost operation.
/// </summary>
public sealed record InitiatePaymentAp2PayPostRequest
{
    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required Ap2PayRequest Body { get; init; }
}
