using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the ListTasksTasksGet operation.
/// </summary>
public sealed record ListTasksTasksGetRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
