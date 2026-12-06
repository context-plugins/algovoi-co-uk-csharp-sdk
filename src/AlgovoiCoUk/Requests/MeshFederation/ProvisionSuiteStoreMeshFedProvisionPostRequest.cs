using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.MeshFederation;

/// <summary>
/// The inputs of the ProvisionSuiteStoreMeshFedProvisionPost operation.
/// </summary>
public sealed record ProvisionSuiteStoreMeshFedProvisionPostRequest
{
    public required ProvisionRequest Body { get; init; }
}
