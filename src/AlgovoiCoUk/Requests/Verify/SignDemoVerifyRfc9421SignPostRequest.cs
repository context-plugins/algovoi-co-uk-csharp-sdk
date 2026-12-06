using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Verify;

/// <summary>
/// The inputs of the SignDemoVerifyRfc9421SignPost operation.
/// </summary>
public sealed record SignDemoVerifyRfc9421SignPostRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
