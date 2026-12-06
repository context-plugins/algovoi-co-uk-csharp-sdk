using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.X402;

/// <summary>
/// The inputs of the VerifyX402VerifyPost operation.
/// </summary>
public sealed record VerifyX402VerifyPostRequest
{
    public TenantId? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required VerifyRequestAlgoVoiGatewayX402Api Body { get; init; }
}
