using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Verify;

/// <summary>
/// The inputs of the MppVerifyV1VerifyPost operation.
/// </summary>
public sealed record MppVerifyV1VerifyPostRequest
{
    public TenantIdMppVerifyV1VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required MppVerifyRequest Body { get; init; }
}
