using AlgovoiCoUk.Models;
using AlgovoiCoUk.Models.AnyOf;

namespace AlgovoiCoUk.Requests.RecurringHostedAuth;

/// <summary>
/// The inputs of the ConfirmTokenV1RecurringAuthTokenConfirmPost operation.
/// </summary>
public sealed record ConfirmTokenV1RecurringAuthTokenConfirmPostRequest
{
    public required string Token { get; init; }

    public IdempotencyKey? IdempotencyKey { get; init; }

    public required HostedAuthConfirmRequest Body { get; init; }
}
