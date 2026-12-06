using System.Collections.Generic;
using System.Text.Json;

namespace AlgovoiCoUk.Requests.Signup;

/// <summary>
/// The inputs of the CloudSignupProxyCloudSignupCreatePost operation.
/// </summary>
public sealed record CloudSignupProxyCloudSignupCreatePostRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
