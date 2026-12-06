using System;
using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.MandatePortal;

/// <summary>
/// The inputs of the PortalTopupInitiateMandatePortalMandateIdTopupInitiatePost operation.
/// </summary>
public sealed record PortalTopupInitiateMandatePortalMandateIdTopupInitiatePostRequest
{
    public required Guid MandateId { get; init; }

    public TenantId? TenantId { get; init; }

    public required TopupInitiateRequest Body { get; init; }
}
