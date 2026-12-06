using AlgovoiCoUk.Core.Validation.Attributes;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurr;

/// <summary>
/// The inputs of the MyInvoicesV1RecurrMeInvoicesGet operation.
/// </summary>
public sealed record MyInvoicesV1RecurrMeInvoicesGetRequest
{
    public SubscriptionId? SubscriptionId { get; init; }

    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    public Authorization? Authorization { get; init; }
}
