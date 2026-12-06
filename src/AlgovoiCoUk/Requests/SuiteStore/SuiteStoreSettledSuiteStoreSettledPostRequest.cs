namespace AlgovoiCoUk.Requests.SuiteStore;

/// <summary>
/// The inputs of the SuiteStoreSettledSuiteStoreSettledPost operation.
/// </summary>
public sealed record SuiteStoreSettledSuiteStoreSettledPostRequest
{
    public string XAlgovoiSignature { get; init; } = "";
}
