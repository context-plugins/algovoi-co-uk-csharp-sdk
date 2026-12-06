namespace AlgovoiCoUk.Requests.Profiles;

/// <summary>
/// The inputs of the GetProfile operation.
/// </summary>
public sealed record GetProfileRequest
{
    /// <summary>
    /// Bench profile identifier (e.g. 'cheap', 'injection', 'mismatch')
    /// </summary>
    public required string ProfileId { get; init; }
}
