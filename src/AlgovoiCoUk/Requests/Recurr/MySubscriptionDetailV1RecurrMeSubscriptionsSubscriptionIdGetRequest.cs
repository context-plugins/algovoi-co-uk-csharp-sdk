using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurr;

/// <summary>
/// The inputs of the MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGet operation.
/// </summary>
public sealed record MySubscriptionDetailV1RecurrMeSubscriptionsSubscriptionIdGetRequest
{
    public required Guid SubscriptionId { get; init; }

    public Authorization? Authorization { get; init; }
}
