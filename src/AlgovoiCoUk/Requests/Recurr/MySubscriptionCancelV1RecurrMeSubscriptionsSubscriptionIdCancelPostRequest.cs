using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurr;

/// <summary>
/// The inputs of the MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPost operation.
/// </summary>
public sealed record MySubscriptionCancelV1RecurrMeSubscriptionsSubscriptionIdCancelPostRequest
{
    public required Guid SubscriptionId { get; init; }

    public Authorization? Authorization { get; init; }
}
