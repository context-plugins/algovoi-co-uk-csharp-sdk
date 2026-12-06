using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the CreateSubscriptionEndpointV1SubscriptionsPost operation.
/// </summary>
public sealed record CreateSubscriptionEndpointV1SubscriptionsPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required SubscriptionCreate Body { get; init; }
}
