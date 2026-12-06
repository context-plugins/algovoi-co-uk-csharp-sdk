using System;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Recurring;

/// <summary>
/// The inputs of the ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePost operation.
/// </summary>
public sealed record ResumeAuthorityEndpointV1RecurringAuthoritiesAuthorityIdResumePostRequest
{
    public required Guid AuthorityId { get; init; }

    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required AuthorityResumeRequest Body { get; init; }
}
