using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.SuiteStore;

/// <summary>
/// The inputs of the SuiteStoreCheckoutSuiteStoreCheckoutPost operation.
/// </summary>
public sealed record SuiteStoreCheckoutSuiteStoreCheckoutPostRequest
{
    public required CheckoutBody Body { get; init; }
}
