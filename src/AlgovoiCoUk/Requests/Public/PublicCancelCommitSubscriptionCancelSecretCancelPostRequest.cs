namespace AlgovoiCoUk.Requests.Public;

/// <summary>
/// The inputs of the PublicCancelCommitSubscriptionCancelSecretCancelPost operation.
/// </summary>
public sealed record PublicCancelCommitSubscriptionCancelSecretCancelPostRequest
{
    public required string CancelSecret { get; init; }
}
