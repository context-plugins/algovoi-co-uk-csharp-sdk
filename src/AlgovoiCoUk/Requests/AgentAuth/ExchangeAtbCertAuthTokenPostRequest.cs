using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.AgentAuth;

/// <summary>
/// The inputs of the ExchangeAtbCertAuthTokenPost operation.
/// </summary>
public sealed record ExchangeAtbCertAuthTokenPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required TokenRequest Body { get; init; }
}
