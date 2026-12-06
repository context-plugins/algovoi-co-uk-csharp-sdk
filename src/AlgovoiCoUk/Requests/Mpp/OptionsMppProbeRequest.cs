using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the OptionsMppProbe operation.
/// </summary>
public sealed record OptionsMppProbeRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
