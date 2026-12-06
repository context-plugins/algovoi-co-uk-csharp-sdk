using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the MessageStreamMessageStreamPost operation.
/// </summary>
public sealed record MessageStreamMessageStreamPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
