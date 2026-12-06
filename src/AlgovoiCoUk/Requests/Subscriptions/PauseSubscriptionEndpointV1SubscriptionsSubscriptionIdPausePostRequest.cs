using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePost operation.
/// </summary>
public sealed record PauseSubscriptionEndpointV1SubscriptionsSubscriptionIdPausePostRequest
{
    public required Guid SubscriptionId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
