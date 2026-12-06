using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Payouts;

/// <summary>
/// The inputs of the CreatePayoutV1PayoutsPost operation.
/// </summary>
public sealed record CreatePayoutV1PayoutsPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required PayoutCreate Body { get; init; }
}
