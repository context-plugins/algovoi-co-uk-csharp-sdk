using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.SuiteStore;

/// <summary>
/// The inputs of the SuiteStoreActivateSuiteStoreOrderTokenActivatePost operation.
/// </summary>
public sealed record SuiteStoreActivateSuiteStoreOrderTokenActivatePostRequest
{
    public required string Token { get; init; }

    public required ActivateBody Body { get; init; }
}
