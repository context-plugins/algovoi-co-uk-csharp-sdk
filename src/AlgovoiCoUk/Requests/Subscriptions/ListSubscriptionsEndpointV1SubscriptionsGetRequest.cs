using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Subscriptions;

/// <summary>
/// The inputs of the ListSubscriptionsEndpointV1SubscriptionsGet operation.
/// </summary>
public sealed record ListSubscriptionsEndpointV1SubscriptionsGetRequest
{
    /// <summary>
    /// Filter by status
    /// </summary>
    public StatusMySubscriptionsV1RecurrMeSubscriptionsGet? Status { get; init; }

    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
