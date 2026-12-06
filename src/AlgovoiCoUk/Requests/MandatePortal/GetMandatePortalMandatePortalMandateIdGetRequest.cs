using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.MandatePortal;

/// <summary>
/// The inputs of the GetMandatePortalMandatePortalMandateIdGet operation.
/// </summary>
public sealed record GetMandatePortalMandatePortalMandateIdGetRequest
{
    public required Guid MandateId { get; init; }

    /// <summary>
    /// Include JWT token in response
    /// </summary>
    public bool IncludeToken { get; init; } = true;

    public TenantId? TenantId { get; init; }
}
