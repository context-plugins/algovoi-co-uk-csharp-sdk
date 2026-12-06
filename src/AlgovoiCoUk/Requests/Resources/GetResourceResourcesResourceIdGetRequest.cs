using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Resources;

/// <summary>
/// The inputs of the GetResourceResourcesResourceIdGet operation.
/// </summary>
public sealed record GetResourceResourcesResourceIdGetRequest
{
    public required string ResourceId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
