using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the GetStatusAp2StatusCartIdGet operation.
/// </summary>
public sealed record GetStatusAp2StatusCartIdGetRequest
{
    public required string CartId { get; init; }

    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
