using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Mandate;

/// <summary>
/// The inputs of the MandatePayMandatePayPost operation.
/// </summary>
public sealed record MandatePayMandatePayPostRequest
{
    public TenantId? TenantId { get; init; }

    public required MandatePayRequest Body { get; init; }
}
