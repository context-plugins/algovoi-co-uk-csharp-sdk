using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the A2AGibberlinkA2AGibberlinkPost operation.
/// </summary>
public sealed record A2AGibberlinkA2AGibberlinkPostRequest
{
    public TenantId? TenantId { get; init; }
}
