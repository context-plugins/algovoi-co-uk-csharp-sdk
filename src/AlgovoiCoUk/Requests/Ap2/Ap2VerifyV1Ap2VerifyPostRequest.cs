using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the Ap2VerifyV1Ap2VerifyPost operation.
/// </summary>
public sealed record Ap2VerifyV1Ap2VerifyPostRequest
{
    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required Ap2VerifyRequest Body { get; init; }
}
