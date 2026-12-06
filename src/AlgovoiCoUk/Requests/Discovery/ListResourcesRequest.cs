namespace AlgovoiCoUk.Requests.Discovery;

/// <summary>
/// The inputs of the ListResources operation.
/// </summary>
public sealed record ListResourcesRequest
{
    /// <summary>
    /// Optional CORS preflight origin (returned in Access-Control-Allow-Origin)
    /// </summary>
    public string? Origin { get; init; }
}
