using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the DeleteMppProbe operation.
/// </summary>
public sealed record DeleteMppProbeRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
