using AlgovoiCoUk.Models;

namespace AlgovoiCoUk.Requests.AtbLicense;

/// <summary>
/// The inputs of the ActivateAtbLicenseActivatePost operation.
/// </summary>
public sealed record ActivateAtbLicenseActivatePostRequest
{
    public required ActivateRequest Body { get; init; }
}
