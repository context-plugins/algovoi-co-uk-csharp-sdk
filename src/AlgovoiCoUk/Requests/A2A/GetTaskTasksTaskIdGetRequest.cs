using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the GetTaskTasksTaskIdGet operation.
/// </summary>
public sealed record GetTaskTasksTaskIdGetRequest
{
    public required string TaskId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
