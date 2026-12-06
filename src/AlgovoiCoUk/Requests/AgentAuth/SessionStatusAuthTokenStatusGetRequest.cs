using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.AgentAuth;

/// <summary>
/// The inputs of the SessionStatusAuthTokenStatusGet operation.
/// </summary>
public sealed record SessionStatusAuthTokenStatusGetRequest
{
    public Authorization? Authorization { get; init; }
}
