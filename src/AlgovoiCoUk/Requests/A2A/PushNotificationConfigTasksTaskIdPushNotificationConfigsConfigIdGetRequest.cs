using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGet operation.
/// </summary>
public sealed record PushNotificationConfigTasksTaskIdPushNotificationConfigsConfigIdGetRequest
{
    public required string TaskId { get; init; }

    public required ConfigId ConfigId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
