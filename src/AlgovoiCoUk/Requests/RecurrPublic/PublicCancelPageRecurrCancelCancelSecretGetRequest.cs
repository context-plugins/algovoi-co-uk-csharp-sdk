namespace AlgovoiCoUk.Requests.RecurrPublic;

/// <summary>
/// The inputs of the PublicCancelPageRecurrCancelCancelSecretGet operation.
/// </summary>
public sealed record PublicCancelPageRecurrCancelCancelSecretGetRequest
{
    public required string CancelSecret { get; init; }
}
