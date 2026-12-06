using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Mpp;

/// <summary>
/// The inputs of the PutMppProbe operation.
/// </summary>
public sealed record PutMppProbeRequest
{
    public IReadOnlyDictionary<string, JsonElement>? Body { get; init; }
}
