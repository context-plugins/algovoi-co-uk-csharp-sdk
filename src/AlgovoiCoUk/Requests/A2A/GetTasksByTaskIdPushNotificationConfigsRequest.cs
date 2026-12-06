using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the GetTasksByTaskIdPushNotificationConfigs operation.
/// </summary>
public sealed record GetTasksByTaskIdPushNotificationConfigsRequest
{
    public required string TaskId { get; init; }

    public ConfigId? ConfigId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
