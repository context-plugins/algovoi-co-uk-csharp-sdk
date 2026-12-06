using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Compliance;

/// <summary>
/// The inputs of the GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGet operation.
/// </summary>
public sealed record GetSettlementEvidenceV1ReceiptSettlementEvidenceSettledPaymentRefGetRequest
{
    public required string SettledPaymentRef { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
