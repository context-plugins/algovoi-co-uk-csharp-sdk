using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the ExtendedAgentCardExtendedAgentCardGet operation.
/// </summary>
public sealed record ExtendedAgentCardExtendedAgentCardGetRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
