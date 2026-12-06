using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the SubmitCartAp2CartPost operation.
/// </summary>
public sealed record SubmitCartAp2CartPostRequest
{
    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required Ap2CartRequest Body { get; init; }
}
