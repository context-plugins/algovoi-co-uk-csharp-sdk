using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Verify;

/// <summary>
/// The inputs of the VerifyVerifyRfc9421Post operation.
/// </summary>
public sealed record VerifyVerifyRfc9421PostRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
