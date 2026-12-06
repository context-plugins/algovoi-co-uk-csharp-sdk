using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.PublicResource;

/// <summary>
/// The inputs of the PublicResourceRTenantShortIdResourceIdGet operation.
/// </summary>
public sealed record PublicResourceRTenantShortIdResourceIdGetRequest
{
    public required string TenantShortId { get; init; }

    public required string ResourceId { get; init; }

    public XPaymentModel? XPayment { get; init; }

    public PaymentSignature? PaymentSignature { get; init; }

    public XAtbCredential? XAtbCredential { get; init; }

    public XAtbZkCredential? XAtbZkCredential { get; init; }
}
