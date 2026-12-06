using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.PaymentLinks;

/// <summary>
/// The inputs of the CreateDynamicPaymentLinkV1PaymentLinksPost operation.
/// </summary>
public sealed record CreateDynamicPaymentLinkV1PaymentLinksPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required DynamicPaymentLinkCreate Body { get; init; }
}
