using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Verify;

/// <summary>
/// The inputs of the ExplainVerifyRfc9421ExplainPost operation.
/// </summary>
public sealed record ExplainVerifyRfc9421ExplainPostRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
