using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePost operation.
/// </summary>
public sealed record RevokeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdRevokePostRequest
{
    public required Guid AuthorityId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }
}
