using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPost operation.
/// </summary>
public sealed record CancelSubscriptionEndpointV1SubscriptionsSubscriptionIdCancelPostRequest
{
    public required Guid SubscriptionId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public Body? Body { get; init; }
}
