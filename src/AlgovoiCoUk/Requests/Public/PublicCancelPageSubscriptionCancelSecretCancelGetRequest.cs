namespace AlgovoiCoUk.Requests.Public;

/// <summary>
/// The inputs of the PublicCancelPageSubscriptionCancelSecretCancelGet operation.
/// </summary>
public sealed record PublicCancelPageSubscriptionCancelSecretCancelGetRequest
{
    public required string CancelSecret { get; init; }
}
