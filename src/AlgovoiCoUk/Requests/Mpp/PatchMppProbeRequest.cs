using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the PatchMppProbe operation.
/// </summary>
public sealed record PatchMppProbeRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
