using System;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatch operation.
/// </summary>
public sealed record UpdateSubscriptionEndpointV1SubscriptionsSubscriptionIdPatchRequest
{
    public required Guid SubscriptionId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required SubscriptionUpdate Body { get; init; }
}
