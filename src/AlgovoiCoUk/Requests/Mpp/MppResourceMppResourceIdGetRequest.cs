using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the MppResourceMppResourceIdGet operation.
/// </summary>
public sealed record MppResourceMppResourceIdGetRequest
{
    public required string ResourceId { get; init; }

    public TenantId? TenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public XTenantId? XTenantId { get; init; }
}
