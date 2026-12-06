using System;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.MandatePortal;

/// <summary>
/// The inputs of the PortalTopupCaptureMandatePortalMandateIdTopupCapturePost operation.
/// </summary>
public sealed record PortalTopupCaptureMandatePortalMandateIdTopupCapturePostRequest
{
    public required Guid MandateId { get; init; }

    /// <summary>
    /// PayPal order token
    /// </summary>
    public required string Token { get; init; }

    public TenantId? TenantId { get; init; }
}
