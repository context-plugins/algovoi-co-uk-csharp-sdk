using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the ManualPullEndpointV1RecurringPullsPost operation.
/// </summary>
public sealed record ManualPullEndpointV1RecurringPullsPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required PullCreate Body { get; init; }
}
