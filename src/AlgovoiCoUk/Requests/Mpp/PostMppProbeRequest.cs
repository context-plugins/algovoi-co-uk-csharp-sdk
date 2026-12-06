using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the PostMppProbe operation.
/// </summary>
public sealed record PostMppProbeRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
