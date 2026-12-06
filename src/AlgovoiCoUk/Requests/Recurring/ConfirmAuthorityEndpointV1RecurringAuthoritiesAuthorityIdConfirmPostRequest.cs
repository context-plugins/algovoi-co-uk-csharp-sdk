using System;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPost operation.
/// </summary>
public sealed record ConfirmAuthorityEndpointV1RecurringAuthoritiesAuthorityIdConfirmPostRequest
{
    public required Guid AuthorityId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required AuthorityConfirmRequest Body { get; init; }
}
