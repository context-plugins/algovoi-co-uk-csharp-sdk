using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the MppSubscriptionResourceMppSubResourceIdPost operation.
/// </summary>
public sealed record MppSubscriptionResourceMppSubResourceIdPostRequest
{
    public required string ResourceId { get; init; }

    public TenantId? TenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public IdempotencyKey? IdempotencyKey { get; init; }

    public XTenantId? XTenantId { get; init; }
}
