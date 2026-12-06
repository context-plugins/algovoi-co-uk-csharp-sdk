using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.A2A;

/// <summary>
/// The inputs of the PushNotificationConfigTasksTaskIdPushNotificationConfigsPost operation.
/// </summary>
public sealed record PushNotificationConfigTasksTaskIdPushNotificationConfigsPostRequest
{
    public required string TaskId { get; init; }

    public ConfigId? ConfigId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
