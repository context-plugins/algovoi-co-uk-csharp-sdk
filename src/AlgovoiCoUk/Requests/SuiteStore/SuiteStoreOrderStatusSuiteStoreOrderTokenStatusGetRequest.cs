namespace AlgovoiCoUk.Requests.SuiteStore;

/// <summary>
/// The inputs of the SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGet operation.
/// </summary>
public sealed record SuiteStoreOrderStatusSuiteStoreOrderTokenStatusGetRequest
{
    public required string Token { get; init; }
}
