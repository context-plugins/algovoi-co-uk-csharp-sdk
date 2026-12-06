using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGet operation.
/// </summary>
public sealed record GetAuthorityEndpointV1RecurringAuthoritiesAuthorityIdGetRequest
{
    public required Guid AuthorityId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
