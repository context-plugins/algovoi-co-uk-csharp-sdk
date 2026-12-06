using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePost operation.
/// </summary>
public sealed record PauseAuthorityEndpointV1RecurringAuthoritiesAuthorityIdPausePostRequest
{
    public required Guid AuthorityId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
