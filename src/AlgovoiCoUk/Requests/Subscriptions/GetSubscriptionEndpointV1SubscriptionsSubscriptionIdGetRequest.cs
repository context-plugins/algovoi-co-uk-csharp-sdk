using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGet operation.
/// </summary>
public sealed record GetSubscriptionEndpointV1SubscriptionsSubscriptionIdGetRequest
{
    public required Guid SubscriptionId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
