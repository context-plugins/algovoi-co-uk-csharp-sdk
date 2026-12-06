using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.Ap2;

/// <summary>
/// The inputs of the SubmitIntentAp2IntentPost operation.
/// </summary>
public sealed record SubmitIntentAp2IntentPostRequest
{
    public TenantIdAp2VerifyV1Ap2VerifyPost? TenantId { get; init; }

    public XTenantId? XTenantId { get; init; }

    public Authorization? Authorization { get; init; }

    public required Ap2IntentRequest Body { get; init; }
}
