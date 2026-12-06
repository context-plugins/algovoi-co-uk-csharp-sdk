using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the GetMppSubByResourceId operation.
/// </summary>
public sealed record GetMppSubByResourceIdRequest
{
    public required string ResourceId { get; init; }

    public TenantId? TenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public IdempotencyKey? IdempotencyKey { get; init; }

    public XTenantId? XTenantId { get; init; }
}
