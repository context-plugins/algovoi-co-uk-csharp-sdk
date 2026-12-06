using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.X402Protected;

/// <summary>
/// The inputs of the GetProtectedResourceProtectedResourceIdGet operation.
/// </summary>
public sealed record GetProtectedResourceProtectedResourceIdGetRequest
{
    public required string ResourceId { get; init; }

    public TenantId? TenantId { get; init; }

    public XPaymentModel? XPayment { get; init; }

    public PaymentSignature? PaymentSignature { get; init; }

    public XAtbCredential? XAtbCredential { get; init; }

    public XAtbZkCredential? XAtbZkCredential { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
