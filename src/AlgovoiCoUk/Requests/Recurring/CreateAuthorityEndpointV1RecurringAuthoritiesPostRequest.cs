using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the CreateAuthorityEndpointV1RecurringAuthoritiesPost operation.
/// </summary>
public sealed record CreateAuthorityEndpointV1RecurringAuthoritiesPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required AuthorityCreate Body { get; init; }
}
