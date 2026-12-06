namespace AlgovoiCoUk.Requests.RecurrPublic;

/// <summary>
/// The inputs of the PublicCancelCommitRecurrCancelCancelSecretPost operation.
/// </summary>
public sealed record PublicCancelCommitRecurrCancelCancelSecretPostRequest
{
    public required string CancelSecret { get; init; }
}
